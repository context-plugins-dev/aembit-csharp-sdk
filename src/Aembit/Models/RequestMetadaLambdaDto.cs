using System.Text.Json.Serialization;

namespace Aembit.Models;

public record RequestMetadaLambdaDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }
}
