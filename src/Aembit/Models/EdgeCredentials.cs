using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Credential data returned to Client Workloads based on your configured Credential Providers
///     For AWS (AwsStsFederation), look in the aws* fields.
///     For API Key and Username/Password, look in their respective fields.
///     For all other types (GCP, OAuth, OIDC, Aembit), the result is in the 'token' field.
/// </summary>
public record EdgeCredentials
{
    /// <summary>
    /// API key credential for authenticating to target services
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiKey")]
    public string? ApiKey { get; init; }

    /// <summary>
    /// Bearer token credential for authenticating to target services/
    /// This field contains the result for:
    /// GoogleWorkloadIdentityFederation (GCP WIF Token), GitLab, GitHub,
    /// and generic JWT/OIDC credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("token")]
    public string? Token { get; init; }

    /// <summary>
    /// Username for basic authentication credentials
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("username")]
    public string? Username { get; init; }

    /// <summary>
    /// Password for basic authentication credentials
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("password")]
    public string? Password { get; init; }

    /// <summary>
    /// AWS access key ID for programmatic access
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccessKeyId")]
    public string? AwsAccessKeyId { get; init; }

    /// <summary>
    /// AWS secret access key for programmatic access
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsSecretAccessKey")]
    public string? AwsSecretAccessKey { get; init; }

    /// <summary>
    /// AWS session token for temporary credentials
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsSessionToken")]
    public string? AwsSessionToken { get; init; }
}
