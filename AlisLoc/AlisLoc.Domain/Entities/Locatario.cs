namespace AlisLoc.Domain.Entities;

public class Locatario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Nacionalidade { get; set; } = "brasileira";
    public string EstadoCivil { get; set; } = string.Empty;
    public string Profissao { get; set; } = string.Empty;
    public string Rg { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string WhatsApp { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public ICollection<Contrato> Contratos { get; set; } = new List<Contrato>();
}