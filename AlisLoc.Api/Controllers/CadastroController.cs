using AlisLoc.Domain.Entities;
using AlisLoc.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlisLoc.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CadastrosController : ControllerBase
{
    private readonly AlisLocDbContext _context;

    public CadastrosController(AlisLocDbContext context)
    {
        _context = context;
    }

    [HttpGet("locadores")]
    public async Task<ActionResult<IEnumerable<Locador>>> GetLocadores() =>
        await _context.Locadores.AsNoTracking().ToListAsync();

    [HttpPost("locadores")]
    public async Task<ActionResult<Locador>> CriarLocador(Locador locador)
    {
        _context.Locadores.Add(locador);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetLocadores), new { id = locador.Id }, locador);
    }

    [HttpGet("imoveis")]
    public async Task<ActionResult<IEnumerable<Imovel>>> GetImoveis() =>
        await _context.Imoveis.Include(i => i.Locador).AsNoTracking().ToListAsync();

    [HttpPost("imoveis")]
    public async Task<ActionResult<Imovel>> CriarImovel(Imovel imovel)
    {
        _context.Imoveis.Add(imovel);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetImoveis), new { id = imovel.Id }, imovel);
    }

    [HttpGet("locatarios")]
    public async Task<ActionResult<IEnumerable<Locatario>>> GetLocatarios() =>
        await _context.Locatarios.AsNoTracking().ToListAsync();

    [HttpPost("locatarios")]
    public async Task<ActionResult<Locatario>> CriarLocatario(Locatario locatario)
    {
        _context.Locatarios.Add(locatario);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetLocatarios), new { id = locatario.Id }, locatario);
    }
}