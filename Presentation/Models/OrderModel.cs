using System.Text.Json.Serialization;

namespace Presentation.Models;

public class OrderModel
{
    [JsonPropertyName("numero")]
    public string Numero { get; set; } = string.Empty;

    [JsonPropertyName("frequencia")]
    public int Frequencia { get; set; }

    [JsonPropertyName("dataHora")]
    public DateTime DataHora { get; set; } = DateTime.Now;

    [JsonPropertyName("quantPorCaixa")]
    public int QuantPorCaixa { get; set; }

    [JsonPropertyName("quantPorPallet")]
    public int QuantPorPallet { get; set; }

    [JsonPropertyName("nomeProduto")]
    public string NomeProduto { get; set; } = string.Empty;
}
