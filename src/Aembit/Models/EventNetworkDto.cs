using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Models;

namespace Aembit.Models;

public record EventNetworkDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientWorkloadIP")]
    public string? ClientWorkloadIp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientWorkloadPort")]
    public int? ClientWorkloadPort { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverWorkloadIP")]
    public string? ServerWorkloadIp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverWorkloadPort")]
    public int? ServerWorkloadPort { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("proxyPort")]
    public int? ProxyPort { get; init; }

    [JsonExtensionData]
    public AdditionalProperties<JsonElement> AdditionalProperties { get; init; } = [];
}
