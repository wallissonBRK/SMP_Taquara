namespace OrdemProducao.Models;

public class ProductLot
{
    public string ProductName { get; set; } = string.Empty;
    public required string NroOP { get; set; }
    public int Quantity { get; set; }
    public List<object> Products { get; set; } = new();
}
