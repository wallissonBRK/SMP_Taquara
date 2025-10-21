using System.Text.Json.Serialization;

namespace Presentation.Models.Dto;

public class OrderModel
{
    [JsonPropertyName("numero")]
    public string Numero { get; set; } = string.Empty;

    [JsonPropertyName("frequencia")]
    public int Frequencia { get; set; }

    [JsonPropertyName("dataHora")]
    public DateTime DataHora { get; set; } = DateTime.Now;

    [JsonPropertyName("quantPorLote")]
    public int QuantPorLote { get; set; }

    [JsonPropertyName("nomeProduto")]
    public string NomeProduto { get; set; } = string.Empty;
    [JsonPropertyName("matUsuario")]
    public int MatUsuario { get; set; }
}
