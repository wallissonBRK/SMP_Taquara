using System.Text.Json.Serialization;

namespace Presentation.Models.Dto;

public class OPModel
{
    [JsonPropertyName("nroOP")]
    public string NroOP { get; set; } = string.Empty;
    [JsonPropertyName("nomeProduto")]
    public string NomeProduto { get; set; } = string.Empty;
}
