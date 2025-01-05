namespace Presentation.Models;

public class PrinterDto
{
    public required string NumberOP { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int UserId { get; set; }
}
