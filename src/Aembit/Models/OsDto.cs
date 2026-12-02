using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Operating system environment information for Client Workload attestation
/// </summary>
public record OsDto
{
    /// <summary>
    /// Environment variables available to the Client Workload
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environment")]
    public EnvironmentDto? Environment { get; init; }
}
