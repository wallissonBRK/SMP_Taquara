namespace OrdemProducao.Models;

public class LotModel
{
    public string ProductName { get; set; } = string.Empty;
    public required string NroOP { get; set; }
    public int Quantity { get; set; }
    public int MatUsuario { get; set; }
    public DateTime DataHora { get; set; } = DateTime.Now;
}
