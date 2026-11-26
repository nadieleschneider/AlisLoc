namespace AlisLoc.Domain.Entities;

public class Locador
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Nacionalidade { get; set; } = "brasileira";
    public string EstadoCivil { get; set; } = string.Empty;
    public string Profissao { get; set; } = string.Empty;
    public string Rg { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string ChavePix { get; set; } = string.Empty;
    public string TitularConta { get; set; } = string.Empty;

    public ICollection<Imovel> Imoveis { get; set; } = new List<Imovel>();
}