namespace Presentation.Models;

public class OrderModel
{
    public string Numero { get; set; } = string.Empty;
    public int Frequencia { get; set; }
    public DateTime DataHora { get; set; } = DateTime.Now;
    public int QuantPorCaixa { get; set; }
    public int QuantPorPallet { get; set; }
    public string NomeProduto { get; set; } = string.Empty;
}
