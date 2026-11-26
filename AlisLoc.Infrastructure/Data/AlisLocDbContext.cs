using AlisLoc.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlisLoc.Infrastructure.Data;

public class AlisLocDbContext : DbContext
{
    public AlisLocDbContext(DbContextOptions<AlisLocDbContext> options) : base(options) { }

    public DbSet<Locador> Locadores => Set<Locador>();
    public DbSet<Imovel> Imoveis => Set<Imovel>();
    public DbSet<Locatario> Locatarios => Set<Locatario>();
    public DbSet<Contrato> Contratos => Set<Contrato>();
    public DbSet<Parcela> Parcelas => Set<Parcela>();
    public DbSet<HistoricoModificacao> HistoricoModificacoes => Set<HistoricoModificacao>();
    public DbSet<DespesaImovel> DespesasImoveis => Set<DespesaImovel>();
    public DbSet<ImpostoContrato> ImpostosContratos => Set<ImpostoContrato>();
    public DbSet<AguaContrato> AguasContratos => Set<AguaContrato>();
}