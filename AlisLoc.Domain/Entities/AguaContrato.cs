namespace AlisLoc.Domain.Entities;

public class AguaContrato
{
    public int Id { get; set; }
    public int ContratoId { get; set; }
    public Contrato? Contrato { get; set; }
    public string MesReferencia { get; set; } = string.Empty; // Ex: "11/2026"
    public decimal Valor { get; set; }
    public DateOnly DataVencimento { get; set; }
    public bool Pago { get; set; }
    public DateOnly? DataPagamento { get; set; }
    public string? FormaPagamento { get; set; }
    public string RegistradoPor { get; set; } = "Nadiele";
}