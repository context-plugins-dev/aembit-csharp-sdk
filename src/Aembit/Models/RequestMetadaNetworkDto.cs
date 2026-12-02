using System.Text.Json.Serialization;

namespace Aembit.Models;

public record RequestMetadaNetworkDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceIP")]
    public string? SourceIp { get; init; }
}
