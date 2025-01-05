namespace PrinterService.Models;

public class PrintedModel
{
    public List<string> SerialNumbers { get; set; } = [];
    public required string NroOP { get; set; }
    public required string ProductName { get; set; }
    public int UserId { get; set; }
}
