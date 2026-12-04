using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Outcome information for an individual Aembit Access Authorization Event
/// </summary>
public record AuthorizationEventOutcomeDtoAuthorizationEventDto
{
    /// <summary>
    /// Result of an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("result")]
    public string? Result { get; init; }

    /// <summary>
    /// Reason for the Result of an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }
}
