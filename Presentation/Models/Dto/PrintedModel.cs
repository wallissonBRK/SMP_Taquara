namespace Presentation.Models.Dto;

public class PrintedModel
{
    public string ProductName { get; set; } = string.Empty;
    public string NroOP { get; set; } = string.Empty;
    public int UserId { get; set; }
    public List<string> SerialNumbers { get; set; } = new List<string>();
}
