using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Credential data returned by your configured Credential Provider
/// </summary>
public record EdgeCredentialsCredentialsResponse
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
