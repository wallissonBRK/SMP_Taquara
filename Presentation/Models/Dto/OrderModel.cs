using System.Text.Json.Serialization;

namespace Presentation.Models.Dto;

public class OrderModel
{
    [JsonPropertyName("numero")]
    public string Numero { get; set; } = string.Empty;

    [JsonPropertyName("nomeProduto")]
    public string NomeProduto { get; set; } = string.Empty;

    [JsonPropertyName("quantPorLote")]
    public int QuantPorLote { get; set; }

    [JsonPropertyName("quantTotal")]
    public int QuantTotal { get; set; }

    [JsonPropertyName("codModelo")]
    public string CodModelo { get; set; } = string.Empty;

    [JsonPropertyName("descricaoModelo")]
    public string DescricaoModelo { get; set; } = string.Empty;

    [JsonPropertyName("dataCriacao")]
    public DateTime DataHora { get; set; }

    [JsonPropertyName("oPFinalizada")]
    public bool OPFinalizada { get; set; }
    public int MatUsuario { get; set; }
}
