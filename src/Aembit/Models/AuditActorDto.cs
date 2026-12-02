using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// DTO for the Actor details of an Aembit Audit Log
/// </summary>
public record AuditActorDto
{
    /// <summary>
    /// The type of Audit Log actor (e.g. User, System, or Role)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// Fully qualified Audit Log Actor name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userName")]
    public string? UserName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary>
    /// Credential Provider ID that was used to generate the Role-based Access Token for this Audit Log action
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialProviderId")]
    public string? CredentialProviderId { get; init; }

    /// <summary>
    /// Access Policy ID that was used to generate the Role-based Access Token for this Audit Log action
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessPolicyId")]
    public string? AccessPolicyId { get; init; }
}
