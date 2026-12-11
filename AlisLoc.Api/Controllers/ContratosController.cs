using AlisLoc.Domain.Entities;
using AlisLoc.Infrastructure.Data;
using AlisLoc.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlisLoc.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContratosController : ControllerBase
{
    private readonly AlisLocDbContext _context;
    private readonly ContratoService _contratoService;
    private readonly ContratoDocxService _docxService;

    public ContratosController(
        AlisLocDbContext context,
        ContratoService contratoService,
        ContratoDocxService docxService)
    {
        _context = context;
        _contratoService = contratoService;
        _docxService = docxService;
    }

    private string ObterUsuarioAtual()
    {
        if (Request.Headers.TryGetValue("X-Usuario", out var valor) && !string.IsNullOrWhiteSpace(valor))
            return valor.ToString().Trim();
        return "Nadiele";
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Contrato>>> GetContratos() =>
        await _context.Contratos
            .Include(c => c.Imovel).ThenInclude(i => i!.Locador)
            .Include(c => c.Locatario)
            .Include(c => c.Parcelas)
            .AsNoTracking()
            .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Contrato>> GetContratoPorId(int id)
    {
        var contrato = await _context.Contratos
            .Include(c => c.Imovel).ThenInclude(i => i!.Locador)
            .Include(c => c.Locatario)
            .Include(c => c.Parcelas)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return contrato is null ? NotFound() : Ok(contrato);
    }

    [HttpPost]
    public async Task<ActionResult<Contrato>> CriarContrato(Contrato contrato)
    {
        var usuario = ObterUsuarioAtual();
        var criado = await _contratoService.CriarContratoComParcelasAsync(contrato);

        _context.HistoricoModificacoes.Add(new HistoricoModificacao
        {
            DataHora = DateTime.Now,
            Usuario = usuario,
            Acao = "Contrato Criado",
            Detalhes = $"Contrato #{criado.Id} criado — Início: {criado.DataInicio:dd/MM/yyyy}, Prazo: {criado.PrazoMeses}m, Valor: R$ {criado.ValorAluguel:N2}"
        });
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetContratoPorId), new { id = criado.Id }, criado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> EditarContrato(int id, [FromBody] EditarContratoRequest req)
    {
        var contrato = await _context.Contratos
            .Include(c => c.Locatario)
            .Include(c => c.Imovel)
            .Include(c => c.Parcelas)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contrato is null)
            return NotFound();

        var usuario = ObterUsuarioAtual();

        if (contrato.Locatario != null && !string.IsNullOrWhiteSpace(req.LocatarioNome))
            contrato.Locatario.Nome = req.LocatarioNome.Trim();

        if (contrato.Imovel != null && !string.IsNullOrWhiteSpace(req.ImovelApelido))
            contrato.Imovel.Apelido = req.ImovelApelido.Trim();

        bool mudouDatasOuPrazo = contrato.DataInicio != req.DataInicio
            || contrato.PrazoMeses != req.PrazoMeses
            || contrato.DiaVencimento != req.DiaVencimento;

        contrato.DataInicio = req.DataInicio;
        contrato.PrazoMeses = req.PrazoMeses;
        contrato.ValorAluguel = req.ValorAluguel;
        contrato.DiaVencimento = req.DiaVencimento;
        contrato.DataFim = req.DataInicio.AddMonths(req.PrazoMeses);

        if (mudouDatasOuPrazo)
        {
            var abertas = contrato.Parcelas.Where(p => !p.Paga && p.DataPagamento == null).ToList();
            _context.Parcelas.RemoveRange(abertas);

            for (int i = 1; i <= req.PrazoMeses; i++)
            {
                if (contrato.Parcelas.Any(p => p.NumeroParcela == i && (p.Paga || p.DataPagamento != null)))
                    continue;

                var mesRef = req.DataInicio.AddMonths(i - 1);
                var ultimoDiaMes = DateTime.DaysInMonth(mesRef.Year, mesRef.Month);
                var dia = Math.Min(req.DiaVencimento, ultimoDiaMes);

                _context.Parcelas.Add(new Parcela
                {
                    ContratoId = contrato.Id,
                    NumeroParcela = i,
                    DataVencimento = new DateOnly(mesRef.Year, mesRef.Month, dia),
                    ValorOriginal = req.ValorAluguel
                });
            }
        }
        else
        {
            foreach (var p in contrato.Parcelas.Where(p => !p.Paga && p.DataPagamento == null))
            {
                p.ValorOriginal = req.ValorAluguel;
            }
        }

        _context.HistoricoModificacoes.Add(new HistoricoModificacao
        {
            DataHora = DateTime.Now,
            Usuario = usuario,
            Acao = "Contrato Editado",
            Detalhes = $"Contrato #{contrato.Id} ({contrato.Locatario?.Nome}) — Início: {contrato.DataInicio:dd/MM/yyyy}, Prazo: {contrato.PrazoMeses}m, Valor: R$ {contrato.ValorAluguel:N2}"
        });

        await _context.SaveChangesAsync();
        return Ok(contrato);
    }

    [HttpPost("parcelas/{parcelaId:int}/pagar")]
    public async Task<ActionResult<Parcela>> PagarParcela(
        int parcelaId,
        [FromQuery] DateOnly? dataPagamento,
        [FromQuery] string? formaPagamento)
    {
        var data = dataPagamento ?? DateOnly.FromDateTime(DateTime.Today);
        var usuario = ObterUsuarioAtual();
        var parcela = await _contratoService.RegistrarPagamentoParcelaAsync(parcelaId, data);

        if (parcela is null)
            return NotFound();

        _context.HistoricoModificacoes.Add(new HistoricoModificacao
        {
            DataHora = DateTime.Now,
            Usuario = usuario,
            Acao = $"Pagamento ({formaPagamento ?? "PIX"})",
            Detalhes = $"Parcela #{parcela.NumeroParcela} (ID {parcela.Id}) paga em {data:dd/MM/yyyy}"
        });
        await _context.SaveChangesAsync();

        return Ok(parcela);
    }

    [HttpPost("{id:int}/reajustar")]
    public async Task<ActionResult<object>> ReajustarContrato(int id, [FromQuery] decimal percentualIndice)
    {
        var usuario = ObterUsuarioAtual();
        var parcelasAtualizadas = await _contratoService.AplicarReajusteEmParcelasPendentesAsync(id, percentualIndice);

        _context.HistoricoModificacoes.Add(new HistoricoModificacao
        {
            DataHora = DateTime.Now,
            Usuario = usuario,
            Acao = "Reajuste Aplicado",
            Detalhes = $"{percentualIndice}% no Contrato #{id} — {parcelasAtualizadas} parcela(s) atualizada(s)"
        });
        await _context.SaveChangesAsync();

        return Ok(new { contratoId = id, percentualIndice, parcelasAtualizadas });
    }

    [HttpPost("{id:int}/encerrar")]
    public async Task<ActionResult<Contrato>> EncerrarContrato(
        int id,
        [FromQuery] DateOnly? dataEncerramento,
        [FromQuery] string? observacao)
    {
        var usuario = ObterUsuarioAtual();
        var data = dataEncerramento ?? DateOnly.FromDateTime(DateTime.Today);
        var contrato = await _contratoService.EncerrarContratoAsync(id, data, observacao);

        if (contrato is null)
            return NotFound();

        _context.HistoricoModificacoes.Add(new HistoricoModificacao
        {
            DataHora = DateTime.Now,
            Usuario = usuario,
            Acao = "Contrato Encerrado",
            Detalhes = $"Contrato #{id} encerrado em {data:dd/MM/yyyy}" +
                       (string.IsNullOrWhiteSpace(observacao) ? "" : $" — {observacao.Trim()}")
        });
        await _context.SaveChangesAsync();

        return Ok(contrato);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> ExcluirContrato(int id)
    {
        var contrato = await _context.Contratos
            .Include(c => c.Parcelas)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contrato is null)
            return NotFound();

        var usuario = ObterUsuarioAtual();

        if (contrato.Parcelas.Any())
            _context.RemoveRange(contrato.Parcelas);

        _context.Contratos.Remove(contrato);

        _context.HistoricoModificacoes.Add(new HistoricoModificacao
        {
            DataHora = DateTime.Now,
            Usuario = usuario,
            Acao = "Contrato Excluído",
            Detalhes = $"Contrato #{id} removido"
        });

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("{id:int}/docx")]
    public async Task<IActionResult> BaixarContratoDocx(int id)
    {
        var contrato = await _context.Contratos
            .Include(c => c.Imovel).ThenInclude(i => i!.Locador)
            .Include(c => c.Locatario)
            .Include(c => c.Parcelas)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contrato is null)
            return NotFound();

        var bytes = _docxService.GerarContratoDocx(contrato);
        return File(
            bytes,
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            $"Contrato_{contrato.Id}.docx");
    }

    [HttpGet("historico")]
    public async Task<ActionResult<IEnumerable<HistoricoModificacao>>> GetHistorico() =>
        await _context.HistoricoModificacoes
            .OrderByDescending(h => h.DataHora)
            .ThenByDescending(h => h.Id)
            .AsNoTracking()
            .ToListAsync();
}

public class EditarContratoRequest
{
    public string LocatarioNome { get; set; } = string.Empty;
    public string ImovelApelido { get; set; } = string.Empty;
    public DateOnly DataInicio { get; set; }
    public int PrazoMeses { get; set; }
    public decimal ValorAluguel { get; set; }
    public int DiaVencimento { get; set; }
}