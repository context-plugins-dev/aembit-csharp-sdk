using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record CpTypeOAuth2ClientCredentialsUiv2DtoProperties
{
    /// <summary>
    /// OAuth Client ID
    /// </summary>
    [JsonPropertyName("clientID")]
    [MinLength(1)]
    public required string ClientId { get; init; }

    /// <summary>
    /// OAuth Client Secret
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientSecret")]
    public string? ClientSecret { get; init; }

    /// <summary>
    /// OAuth Scopes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scope")]
    public string? Scope { get; init; }

    /// <summary>
    /// Custom Claims that are added to the Access Token
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customParameters")]
    public IReadOnlyList<CpTypeOAuth2CustomParameters>? CustomParameters { get; init; }

    /// <summary>
    /// OAuth Token URL for handling token requests
    /// </summary>
    [JsonPropertyName("url")]
    [MinLength(1)]
    public required string Url { get; init; }

    /// <summary>
    /// Defines how credential would be transmitted. Accepted value: 'postBody', 'authHeader'
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialStyle")]
    public string? CredentialStyle { get; init; }
}
