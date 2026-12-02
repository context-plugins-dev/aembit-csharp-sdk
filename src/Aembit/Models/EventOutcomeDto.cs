using System.Text.Json.Serialization;
using Aembit.Core.Models;

namespace Aembit.Models;

public record EventOutcomeDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("result")]
    public string? Result { get; init; }

    [JsonExtensionData]
    public AdditionalProperties<object> AdditionalProperties { get; init; } = [];
}
