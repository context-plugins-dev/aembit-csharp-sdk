using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// GCP-specific attestation data for Client Workload identification
/// </summary>
public record GcpAttestationDto
{
    /// <summary>
    /// Identity token for workload attestation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identityToken")]
    public string? IdentityToken { get; init; }

    /// <summary>
    /// Base64-encoded GCP instance identity document
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceDocument")]
    public string? InstanceDocument { get; init; }
}
