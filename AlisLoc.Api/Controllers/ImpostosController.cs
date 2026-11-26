using AlisLoc.Domain.Entities;
using AlisLoc.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlisLoc.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImpostosController : ControllerBase
{
    private readonly AlisLocDbContext _context;

    public ImpostosController(AlisLocDbContext context)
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
    public async Task<ActionResult<IEnumerable<ImpostoContrato>>> GetImpostos()
    {
        var lista = await _context.ImpostosContratos
            .Include(i => i.Contrato)
                .ThenInclude(c => c!.Locatario)
            .Include(i => i.Contrato)
                .ThenInclude(c => c!.Imovel)
            .OrderByDescending(i => i.AnoReferencia)
            .ThenBy(i => i.ContratoId)
            .ThenBy(i => i.NumeroParcela)
            .AsNoTracking()
            .ToListAsync();

        return Ok(lista);
    }

    [HttpPost]
    public async Task<IActionResult> LancarImposto([FromBody] LancarImpostoRequest req)
    {
        if (req.QuantidadeParcelas < 1 || req.QuantidadeParcelas > 3)
            return BadRequest("O imposto pode ser parcelado em 1x, 2x ou 3x.");

        if (req.ValorTotal <= 0)
            return BadRequest("Informe um valor total maior que zero.");

        var contrato = await _context.Contratos
            .Include(c => c.Locatario)
            .FirstOrDefaultAsync(c => c.Id == req.ContratoId);

        if (contrato is null)
            return NotFound("Contrato não encontrado.");

        var usuario = ObterUsuarioAtual();
        var valorBaseParcela = Math.Round(req.ValorTotal / req.QuantidadeParcelas, 2);
        var diferencaCentavos = req.ValorTotal - (valorBaseParcela * req.QuantidadeParcelas);

        for (int i = 1; i <= req.QuantidadeParcelas; i++)
        {
            var valorParcela = i == req.QuantidadeParcelas
                ? valorBaseParcela + diferencaCentavos
                : valorBaseParcela;

            _context.ImpostosContratos.Add(new ImpostoContrato
            {
                ContratoId = contrato.Id,
                AnoReferencia = req.AnoReferencia,
                NumeroParcela = i,
                TotalParcelas = req.QuantidadeParcelas,
                Valor = valorParcela,
                DataVencimento = req.PrimeiroVencimento.AddMonths(i - 1),
                Pago = false,
                RegistradoPor = usuario
            });
        }

        _context.HistoricoModificacoes.Add(new HistoricoModificacao
        {
            DataHora = DateTime.Now,
            Usuario = usuario,
            Acao = "Imposto Anual Lançado",
            Detalhes = $"IPTU/Imposto {req.AnoReferencia} — {contrato.Locatario?.Nome ?? $"Contrato #{contrato.Id}"} | Total: R$ {req.ValorTotal:N2} em {req.QuantidadeParcelas}x"
        });

        await _context.SaveChangesAsync();
        return Ok(new { mensagem = "Imposto lançado com sucesso." });
    }

    [HttpPost("{id:int}/pagar")]
    public async Task<IActionResult> PagarImposto(
        int id,
        [FromQuery] DateOnly? dataPagamento,
        [FromQuery] string? formaPagamento)
    {
        var item = await _context.ImpostosContratos
            .Include(i => i.Contrato)
                .ThenInclude(c => c!.Locatario)
            .FirstOrDefaultAsync(i => i.Id == id);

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
            Acao = $"Imposto Pago ({forma})",
            Detalhes = $"IPTU/Imposto {item.AnoReferencia} ({item.NumeroParcela}/{item.TotalParcelas}) — {item.Contrato?.Locatario?.Nome ?? $"Contrato #{item.ContratoId}"} | R$ {item.Valor:N2} em {data:dd/MM/yyyy}"
        });

        await _context.SaveChangesAsync();
        return Ok(item);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> ExcluirImposto(int id)
    {
        var item = await _context.ImpostosContratos
            .Include(i => i.Contrato)
                .ThenInclude(c => c!.Locatario)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item is null)
            return NotFound();

        var usuario = ObterUsuarioAtual();
        _context.ImpostosContratos.Remove(item);

        _context.HistoricoModificacoes.Add(new HistoricoModificacao
        {
            DataHora = DateTime.Now,
            Usuario = usuario,
            Acao = "Parcela de Imposto Removida",
            Detalhes = $"IPTU/Imposto {item.AnoReferencia} ({item.NumeroParcela}/{item.TotalParcelas}) — {item.Contrato?.Locatario?.Nome ?? $"Contrato #{item.ContratoId}"}"
        });

        await _context.SaveChangesAsync();
        return NoContent();
    }
}

public class LancarImpostoRequest
{
    public int ContratoId { get; set; }
    public int AnoReferencia { get; set; }
    public decimal ValorTotal { get; set; }
    public int QuantidadeParcelas { get; set; } = 1;
    public DateOnly PrimeiroVencimento { get; set; }
}