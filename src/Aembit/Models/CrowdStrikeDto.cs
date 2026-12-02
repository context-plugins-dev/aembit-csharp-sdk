using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// CrowdStrike agent information for endpoint security attestation
/// </summary>
public record CrowdStrikeDto
{
    /// <summary>
    /// Unique identifier for the CrowdStrike agent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentId")]
    public string? AgentId { get; init; }
}
