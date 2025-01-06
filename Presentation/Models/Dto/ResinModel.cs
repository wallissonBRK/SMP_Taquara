namespace Presentation.Models.Dto;

public class ResinModel
{
    public string NroSerie { get; set; } = string.Empty;
    public int StsResina { get; set; } = 10;
    public DateTime DataHora { get; set; } = DateTime.Now;
    public int MatUsuario { get; set; }
}
