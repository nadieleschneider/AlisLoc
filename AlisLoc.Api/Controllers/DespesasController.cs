using AlisLoc.Domain.Entities;
using AlisLoc.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlisLoc.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DespesasController : ControllerBase
{
    private readonly AlisLocDbContext _context;

    public DespesasController(AlisLocDbContext context)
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
    public async Task<ActionResult<IEnumerable<DespesaImovel>>> GetDespesas() =>
        await _context.DespesasImoveis
            .Include(d => d.Imovel)
            .OrderByDescending(d => d.DataDespesa)
            .ThenByDescending(d => d.Id)
            .AsNoTracking()
            .ToListAsync();

    [HttpPost]
    public async Task<ActionResult<DespesaImovel>> CriarDespesa(DespesaImovel despesa)
    {
        var usuario = ObterUsuarioAtual();
        despesa.RegistradoPor = usuario;

        _context.DespesasImoveis.Add(despesa);
        await _context.SaveChangesAsync();

        var imovel = await _context.Imoveis.AsNoTracking().FirstOrDefaultAsync(i => i.Id == despesa.ImovelId);
        var nomeImovel = imovel?.Apelido ?? $"Imóvel #{despesa.ImovelId}";

        _context.HistoricoModificacoes.Add(new HistoricoModificacao
        {
            DataHora = DateTime.Now,
            Usuario = usuario,
            Acao = "Despesa Registrada",
            Detalhes = $"{nomeImovel} — {despesa.Descricao} | Valor: R$ {despesa.Valor:N2} em {despesa.DataDespesa:dd/MM/yyyy}"
        });
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetDespesas), new { id = despesa.Id }, despesa);
    }
}