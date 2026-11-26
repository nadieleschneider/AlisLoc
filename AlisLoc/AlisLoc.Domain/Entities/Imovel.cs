namespace AlisLoc.Domain.Entities;

public class Imovel
{
    public int Id { get; set; }
    public string Apelido { get; set; } = string.Empty; // Ex.: "Apto 01 - Flor da Serra"
    public string EnderecoCompleto { get; set; } = string.Empty;
    public string Cidade { get; set; } = "Joaçaba";
    public string Uf { get; set; } = "SC";
    public string Tipo { get; set; } = "APARTAMENTO";
    public string CorPinturaPadrao { get; set; } = "Branco Gelo";
    public string AcabamentoTinta { get; set; } = "Semi-brilho (Suvinil)";

    public int LocadorId { get; set; }
    public Locador? Locador { get; set; }

    public ICollection<Contrato> Contratos { get; set; } = new List<Contrato>();
}