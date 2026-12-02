using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Identity and attestation information for a Client Workload requesting credentials
/// </summary>
public record ClientWorkloadDetails
{
    /// <summary>
    /// IP address of the requesting Client Workload
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceIP")]
    public string? SourceIp { get; init; }

    /// <summary>
    /// AWS-specific attestation data for Client Workload identification
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aws")]
    public AwsDto? Aws { get; init; }

    /// <summary>
    /// Azure-specific attestation data for Client Workload identification
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("azure")]
    public AzureAttestationDto? Azure { get; init; }

    /// <summary>
    /// GCP-specific attestation data for Client Workload identification
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gcp")]
    public GcpAttestationDto? Gcp { get; init; }

    /// <summary>
    /// Operating system environment information for Client Workload attestation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("os")]
    public OsDto? Os { get; init; }

    /// <summary>
    /// Kubernetes-specific attestation data for Kubernetes pod identification
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("k8s")]
    public K8SDto? K8S { get; init; }

    /// <summary>
    /// Host system information for Client Workload attestation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("host")]
    public HostDto? Host { get; init; }

    /// <summary>
    /// JWT-based identity token attestation for CI/CD platforms
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("github")]
    public IdentityTokenAttestationDto? Github { get; init; }

    /// <summary>
    /// JWT-based identity token attestation for CI/CD platforms
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terraform")]
    public IdentityTokenAttestationDto? Terraform { get; init; }

    /// <summary>
    /// JWT-based identity token attestation for CI/CD platforms
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gitlab")]
    public IdentityTokenAttestationDto? Gitlab { get; init; }

    /// <summary>
    /// JWT-based identity token attestation for CI/CD platforms
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oidc")]
    public IdentityTokenAttestationDto? Oidc { get; init; }
}
