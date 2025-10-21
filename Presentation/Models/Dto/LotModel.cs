namespace Presentation.Models.Dto;

public class LotModel
{
    public string ProductName { get; set; } = string.Empty;
    public required string NroOP { get; set; }
    public int Quantidade { get; set; }
    public int MatUsuario { get; set; }
}
