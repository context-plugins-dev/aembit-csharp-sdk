using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Individual Credential Provider Integration
/// </summary>
public record GitLabCredentialProviderIntegrationDtoProperties
{
    [JsonPropertyName("url")]
    [MinLength(1)]
    [RegularExpression("^https://[a-zA-Z0-9\\-.]+\\.[a-zA-Z]{2,}(:\\d+)?(/\\S*)?$")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userId")]
    public string? UserId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topLevelGroupId")]
    public string? TopLevelGroupId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personalAccessToken")]
    public string? PersonalAccessToken { get; init; }
}
