using System.Text.Json.Serialization;

namespace Aembit.Models;

public record RequestMetadaAembitDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientId")]
    public string? ClientId { get; init; }
}
