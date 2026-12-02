using System.Text.Json.Serialization;

namespace Aembit.Models;

public record CrowdStrikeAccessConditionDtoProperties
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchLocalIP")]
    public bool? MatchLocalIp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchHostname")]
    public bool? MatchHostname { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchMacAddress")]
    public bool? MatchMacAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchSerialNumber")]
    public bool? MatchSerialNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preventRestrictedFunctionalityMode")]
    public bool? PreventRestrictedFunctionalityMode { get; init; }
}
