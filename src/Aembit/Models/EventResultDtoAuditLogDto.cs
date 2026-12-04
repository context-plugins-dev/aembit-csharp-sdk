using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Attestation Result DTO for an AgentController of an Aembit Audit Log
/// </summary>
public record EventResultDtoAuditLogDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attribute")]
    public string? Attribute { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expectedValue")]
    public string? ExpectedValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actualValue")]
    public string? ActualValue { get; init; }
}
