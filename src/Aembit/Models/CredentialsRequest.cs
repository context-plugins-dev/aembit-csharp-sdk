using System.Text.Json.Serialization;
using Aembit.Models.Enums;

namespace Aembit.Models;

/// <summary>
/// Request payload for retrieving credentials for a Client Workload
/// </summary>
public record CredentialsRequest
{
    /// <summary>
    /// Identity and attestation details for the client workload requesting credentials.
    /// Populate this object with the same workload identity context used for /edge/v1/auth,
    /// including any platform-specific attestation fields required for that workload type (for
    /// example, Kubernetes service account token, OIDC identity token, or cloud instance attestation data).
    /// These fields are evaluated as part of access policy matching for the credentials request.
    /// </summary>
    [JsonPropertyName("client")]
    public required ClientWorkloadDetails1AembitEdgeCredentialsApi Client { get; init; }

    /// <summary>
    /// Target resource details for which the credential is being requested.
    /// </summary>
    [JsonPropertyName("server")]
    public required ServerWorkloadDetails1 Server { get; init; }

    /// <summary>
    /// Type of credential being requested from your configured Credential Provider
    /// </summary>
    [JsonPropertyName("credentialType")]
    public required CredentialProviderTypes2 CredentialType { get; init; }

    /// <summary>
    /// Filter values to be used if your access policy is configured with multiple credential providers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionMetadata")]
    public ConnectionMetadata1? ConnectionMetadata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certSigningRequest")]
    public string? CertSigningRequest { get; init; }
}
