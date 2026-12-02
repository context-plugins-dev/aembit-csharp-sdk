using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Models.Enums;

namespace Aembit.Models;

/// <summary>
/// Individual SSO Identity Provider
/// </summary>
public record OidcIdentityProviderDtoProperties
{
    /// <summary>
    /// Type of the remote SSO Identity Provider (e.g. SAMLv2 (default) or OIDCv1)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonPropertyName("oidcBaseURL")]
    [MinLength(1)]
    public required string OidcBaseUrl { get; init; }

    [JsonPropertyName("clientId")]
    [MinLength(1)]
    public required string ClientId { get; init; }

    [JsonPropertyName("scopes")]
    [MinLength(1)]
    public required string Scopes { get; init; }

    [JsonPropertyName("authType")]
    public required OidcClientAuthType AuthType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientSecret")]
    public string? ClientSecret { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pkceRequired")]
    public bool? PkceRequired { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aembitRedirectUrl")]
    public string? AembitRedirectUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aembitJwksUrl")]
    public string? AembitJwksUrl { get; init; }
}
