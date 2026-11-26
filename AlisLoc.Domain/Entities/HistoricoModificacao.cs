namespace AlisLoc.Domain.Entities;

public class HistoricoModificacao
{
    public int Id { get; set; }
    public DateTime DataHora { get; set; } = DateTime.Now;
    public string Usuario { get; set; } = "Nadiele";
    public string Acao { get; set; } = string.Empty;
    public string Detalhes { get; set; } = string.Empty;
}