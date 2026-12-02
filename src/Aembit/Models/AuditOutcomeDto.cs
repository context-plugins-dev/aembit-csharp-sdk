using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// DTO for the Outcome of an individual Aembit Audit Log
/// </summary>
public record AuditOutcomeDto
{
    /// <summary>
    /// Reason for the outcome of this Aembit Audit Log
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// Outcome of the action associated with this Aembit Audit Log
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("result")]
    public string? Result { get; init; }
}
