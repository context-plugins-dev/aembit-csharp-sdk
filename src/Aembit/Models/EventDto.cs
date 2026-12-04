using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Models;

namespace Aembit.Models;

public record EventDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public EventMetaDto? Meta { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("network")]
    public EventNetworkDto? Network { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome")]
    public EventOutcomeDto? Outcome { get; init; }

    [JsonExtensionData]
    public AdditionalProperties<JsonElement> AdditionalProperties { get; init; } = [];
}
