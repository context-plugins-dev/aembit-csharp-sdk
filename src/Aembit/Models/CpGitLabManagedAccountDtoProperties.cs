using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record CpGitLabManagedAccountDtoProperties
{
    /// <summary>
    /// Comma separated list of GitLab Group Identifiers or Paths
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupIds")]
    public string? GroupIds { get; init; }

    /// <summary>
    /// Comma separated list of GitLab Project Identifiers or Paths
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectIds")]
    public string? ProjectIds { get; init; }

    /// <summary>
    /// Access level code to use while assigning Managed Service Account to a group or a project
    /// </summary>
    [JsonPropertyName("accessLevel")]
    public required int AccessLevel { get; init; }

    /// <summary>
    /// Lifetime (in seconds) of a Personal Access Token of the Managed Service Account
    /// </summary>
    [JsonPropertyName("lifetimeInSeconds")]
    public required int LifetimeInSeconds { get; init; }

    /// <summary>
    /// A space separated list of scopes to be specified when requesting a Personal Access Token of a Managed Service Account
    /// </summary>
    [JsonPropertyName("scope")]
    [MinLength(1)]
    public required string Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// GitLab user ID of the Managed Service Account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userId")]
    public int? UserId { get; init; }

    /// <summary>
    /// GitLab username of the Managed Service Account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("username")]
    public string? Username { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenSensitiveDataId")]
    public Guid? TokenSensitiveDataId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenId")]
    public string? TokenId { get; init; }

    /// <summary>
    /// Expiration timestamp of the Personal Access Token of the Managed Service Account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenExpiration")]
    public DateTimeOffset? TokenExpiration { get; init; }

    /// <summary>
    /// Timestamp of the latest operation performed with the Personal Access Token of the Managed Service Account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastOperationTimestamp")]
    public DateTimeOffset? LastOperationTimestamp { get; init; }

    /// <summary>
    /// Status of the Personal Access Token of the Managed Service Account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// Contains an error message related to the last unsuccessful operation using the Personal Access Token of the Managed Service Account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// ID of the Credential Provider Integration with which this Managed GitLab Account Credential Provider is associated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialProviderIntegrationExternalId")]
    public Guid? CredentialProviderIntegrationExternalId { get; init; }
}
