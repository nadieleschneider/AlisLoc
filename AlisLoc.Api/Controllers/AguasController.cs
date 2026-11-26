using AlisLoc.Domain.Entities;
using AlisLoc.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlisLoc.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AguasController : ControllerBase
{
    private readonly AlisLocDbContext _context;

    public AguasController(AlisLocDbContext context)
    {
        _context = context;
    }

    private string ObterUsuarioAtual()
    {
        if (Request.Headers.TryGetValue("X-Usuario", out var valor) && !string.IsNullOrWhiteSpace(valor))
            return valor.ToString().Trim();
        return "Nadiele";
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AguaContrato>>> GetAguas()
    {
        var lista = await _context.AguasContratos
            .Include(a => a.Contrato)
                .ThenInclude(c => c!.Locatario)
            .Include(a => a.Contrato)
                .ThenInclude(c => c!.Imovel)
            .OrderByDescending(a => a.DataVencimento)
            .ThenBy(a => a.ContratoId)
            .AsNoTracking()
            .ToListAsync();

        return Ok(lista);
    }

    [HttpPost]
    public async Task<IActionResult> LancarAgua([FromBody] LancarAguaRequest req)
    {
        if (req.Valor <= 0)
            return BadRequest("Informe um valor maior que zero para a água.");

        if (string.IsNullOrWhiteSpace(req.MesReferencia))
            return BadRequest("Informe o mês de referência (ex: 11/2026).");

        var contrato = await _context.Contratos
            .Include(c => c.Locatario)
            .FirstOrDefaultAsync(c => c.Id == req.ContratoId);

        if (contrato is null)
            return NotFound("Contrato não encontrado.");

        var usuario = ObterUsuarioAtual();

        var item = new AguaContrato
        {
            ContratoId = contrato.Id,
            MesReferencia = req.MesReferencia.Trim(),
            Valor = req.Valor,
            DataVencimento = req.DataVencimento,
            Pago = req.Pago,
            DataPagamento = req.Pago ? (req.DataPagamento ?? DateOnly.FromDateTime(DateTime.Today)) : null,
            FormaPagamento = req.Pago ? (string.IsNullOrWhiteSpace(req.FormaPagamento) ? "PIX" : req.FormaPagamento.Trim()) : null,
            RegistradoPor = usuario
        };

        _context.AguasContratos.Add(item);

        _context.HistoricoModificacoes.Add(new HistoricoModificacao
        {
            DataHora = DateTime.Now,
            Usuario = usuario,
            Acao = req.Pago ? "Água Lançada (Paga)" : "Água Lançada (Pendente)",
            Detalhes = $"Água {item.MesReferencia} — {contrato.Locatario?.Nome ?? $"Contrato #{contrato.Id}"} | R$ {item.Valor:N2}"
        });

        await _context.SaveChangesAsync();
        return Ok(item);
    }

    [HttpPost("{id:int}/pagar")]
    public async Task<IActionResult> PagarAgua(
        int id,
        [FromQuery] DateOnly? dataPagamento,
        [FromQuery] string? formaPagamento)
    {
        var item = await _context.AguasContratos
            .Include(a => a.Contrato)
                .ThenInclude(c => c!.Locatario)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (item is null)
            return NotFound();

        var usuario = ObterUsuarioAtual();
        var data = dataPagamento ?? DateOnly.FromDateTime(DateTime.Today);
        var forma = string.IsNullOrWhiteSpace(formaPagamento) ? "PIX" : formaPagamento.Trim();

        item.Pago = true;
        item.DataPagamento = data;
        item.FormaPagamento = forma;

        _context.HistoricoModificacoes.Add(new HistoricoModificacao
        {
            DataHora = DateTime.Now,
            Usuario = usuario,
            Acao = $"Água Paga ({forma})",
            Detalhes = $"Água {item.MesReferencia} — {item.Contrato?.Locatario?.Nome ?? $"Contrato #{item.ContratoId}"} | R$ {item.Valor:N2} em {data:dd/MM/yyyy}"
        });

        await _context.SaveChangesAsync();
        return Ok(item);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> ExcluirAgua(int id)
    {
        var item = await _context.AguasContratos
            .Include(a => a.Contrato)
                .ThenInclude(c => c!.Locatario)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (item is null)
            return NotFound();

        var usuario = ObterUsuarioAtual();
        _context.AguasContratos.Remove(item);

        _context.HistoricoModificacoes.Add(new HistoricoModificacao
        {
            DataHora = DateTime.Now,
            Usuario = usuario,
            Acao = "Lançamento de Água Removido",
            Detalhes = $"Água {item.MesReferencia} — {item.Contrato?.Locatario?.Nome ?? $"Contrato #{item.ContratoId}"}"
        });

        await _context.SaveChangesAsync();
        return NoContent();
    }
}

public class LancarAguaRequest
{
    public int ContratoId { get; set; }
    public string MesReferencia { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateOnly DataVencimento { get; set; }
    public bool Pago { get; set; }
    public DateOnly? DataPagamento { get; set; }
    public string? FormaPagamento { get; set; }
}