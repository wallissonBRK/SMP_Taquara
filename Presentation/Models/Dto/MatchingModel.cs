namespace Presentation.Models.Dto;

public class MatchingModel
{
    public string NroSerie { get; set; } = string.Empty;
    public string NroModulo1 { get; set; } = string.Empty;
    public string NroModulo2 { get; set; } = string.Empty;
    public string NroModulo3 { get; set; } = string.Empty;
    public bool CasModulo { get; set; }
    public int MatUsuarioCM { get; set; }
}
