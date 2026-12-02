using System.Text.Json.Serialization;

namespace Aembit.Models;

public record RequestMetadaGcpDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAccount")]
    public string? ServiceAccount { get; init; }
}
