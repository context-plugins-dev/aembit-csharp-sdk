using System.Text.Json.Serialization;

namespace Aembit.Models;

public record JsonNodeOptions
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propertyNameCaseInsensitive")]
    public bool? PropertyNameCaseInsensitive { get; init; }
}
