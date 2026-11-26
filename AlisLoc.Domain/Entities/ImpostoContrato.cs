namespace AlisLoc.Domain.Entities;

public class ImpostoContrato
{
    public int Id { get; set; }
    public int ContratoId { get; set; }
    public Contrato? Contrato { get; set; }
    public int AnoReferencia { get; set; }
    public int NumeroParcela { get; set; }
    public int TotalParcelas { get; set; }
    public decimal Valor { get; set; }
    public DateOnly DataVencimento { get; set; }
    public bool Pago { get; set; }
    public DateOnly? DataPagamento { get; set; }
    public string? FormaPagamento { get; set; }
    public string RegistradoPor { get; set; } = "Nadiele";
}