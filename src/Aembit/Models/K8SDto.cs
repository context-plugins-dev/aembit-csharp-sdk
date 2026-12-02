using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Kubernetes-specific attestation data for Kubernetes pod identification
/// </summary>
public record K8SDto
{
    /// <summary>
    /// Kubernetes service account JWT token
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAccountToken")]
    public string? ServiceAccountToken { get; init; }
}
