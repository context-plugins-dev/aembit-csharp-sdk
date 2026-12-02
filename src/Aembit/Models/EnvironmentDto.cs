using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Environment variables available to the Client Workload
/// </summary>
public record EnvironmentDto
{
    /// <summary>
    /// Kubernetes pod name environment variable
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("K8S_POD_NAME")]
    public string? K8SPodName { get; init; }

    /// <summary>
    /// Aembit Client Workload identifier environment variable
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CLIENT_WORKLOAD_ID")]
    public string? ClientWorkloadId { get; init; }

    /// <summary>
    /// Kubernetes Trust Provider identifier environment variable
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KUBERNETES_PROVIDER_ID")]
    public string? KubernetesProviderId { get; init; }

    /// <summary>
    /// Aembit Resource Set identifier environment variable
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AEMBIT_RESOURCE_SET_ID")]
    public string? AembitResourceSetId { get; init; }
}
