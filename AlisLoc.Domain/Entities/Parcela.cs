namespace AlisLoc.Domain.Entities;

public class Parcela
{
    public int Id { get; set; }
    public int ContratoId { get; set; }
    public Contrato? Contrato { get; set; }

    public int NumeroParcela { get; set; }
    public DateOnly DataVencimento { get; set; }
    public decimal ValorOriginal { get; set; }

    public DateOnly? DataPagamento { get; set; }
    public decimal? ValorMultaPago { get; set; }
    public decimal? ValorJurosPago { get; set; }
    public decimal? ValorTotalPago { get; set; }
    public bool Paga => DataPagamento.HasValue;
}