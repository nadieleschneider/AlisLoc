namespace AlisLoc.Domain.Entities;

public class Contrato
{
    public int Id { get; set; }
    public int ImovelId { get; set; }
    public Imovel? Imovel { get; set; }

    public int LocatarioId { get; set; }
    public Locatario? Locatario { get; set; }

    public DateOnly DataInicio { get; set; }
    public DateOnly DataFim { get; set; }
    public int PrazoMeses { get; set; } = 12;

    public decimal ValorAluguel { get; set; }
    public int DiaVencimento { get; set; } = 10;
    public string IndiceReajuste { get; set; } = "IGP-M";

    public decimal PercentualMultaAtraso { get; set; } = 10.0m; // 10%
    public decimal PercentualJurosMensal { get; set; } = 1.0m;  // 1% ao mês

    // Garantia e Vistoria Inicial (Anexo I)
    public string TipoGarantia { get; set; } = "Caução em dinheiro";
    public decimal ValorCaucao { get; set; }
    public string LeituraLuzInicial { get; set; } = string.Empty;
    public string LeituraAguaInicial { get; set; } = string.Empty;
    public int QuantidadeChaves { get; set; } = 2;
    public string ObservacoesVistoria { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;

    public ICollection<Parcela> Parcelas { get; set; } = new List<Parcela>();
}