namespace CasamentoModulos.Models;

public class MatchingModel
{
    public required string NroSerie { get; set; }
    public string NroModulo1 { get; set; } = string.Empty;
    public string NroModulo2 { get; set; } = string.Empty;
    public string NroModulo3 { get; set; } = string.Empty;
    public bool CasModulo { get; set; }
    public DateTime DataHoraCM { get; set; }
    public int MatUsuarioCM { get; set; }
}
