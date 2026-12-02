using System.Text.Json.Serialization;

namespace Aembit.Models;

public record RequestMetadaHostDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostname")]
    public string? Hostname { get; init; }
}
