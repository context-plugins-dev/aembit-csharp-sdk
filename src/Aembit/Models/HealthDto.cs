using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Aembit Health Status
/// </summary>
public record HealthDto
{
    /// <summary>
    /// Aembit Health Status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// Aembit Cloud Version
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    /// <summary>
    /// Aembit Cloud Version Git SHA
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gitSHA")]
    public string? GitSha { get; init; }

    /// <summary>
    /// Aembit Cloud Requested Hostname
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("host")]
    public string? Host { get; init; }

    /// <summary>
    /// Aembit Cloud Authenticated User Email
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public string? User { get; init; }

    /// <summary>
    /// Aembit Cloud Authenticated User Full Name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userFullName")]
    public string? UserFullName { get; init; }

    /// <summary>
    /// Aembit Cloud Tenant ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tenant")]
    public string? Tenant { get; init; }

    /// <summary>
    /// Aembit Cloud Session Expiration
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionExpiresAt")]
    public string? SessionExpiresAt { get; init; }
}
