namespace AlisLoc.Domain.Entities;

public class DespesaImovel
{
    public int Id { get; set; }
    public int ImovelId { get; set; }
    public Imovel? Imovel { get; set; }
    public DateOnly DataDespesa { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string RegistradoPor { get; set; } = "Nadiele";
}