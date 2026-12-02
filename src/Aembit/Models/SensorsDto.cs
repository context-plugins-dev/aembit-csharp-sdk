using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Security sensor data for enhanced Client Workload attestation
/// </summary>
public record SensorsDto
{
    /// <summary>
    /// CrowdStrike agent information for endpoint security attestation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("crowdStrike")]
    public CrowdStrikeDto? CrowdStrike { get; init; }
}
