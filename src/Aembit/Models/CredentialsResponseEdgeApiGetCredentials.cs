using System;
using System.Text.Json.Serialization;
using Aembit.Models.Enums;

namespace Aembit.Models;

/// <summary>
/// Response containing credentials that a Client Workload requests with expiration details
/// </summary>
public record CredentialsResponseEdgeApiGetCredentials
{
    /// <summary>
    /// Type of credential returned by your configured Credential Provider
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialType")]
    public CredentialProviderTypesCredentialsResponse? CredentialType { get; init; }

    /// <summary>
    /// Token expiration time in ISO 8601 format, null for non-expiring credentials
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiresAt")]
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>
    /// Credential data returned by your configured Credential Provider
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public EdgeCredentialsCredentialsResponse? Data { get; init; }
}
