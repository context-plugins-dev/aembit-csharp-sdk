using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record CpTypeOAuth2AuthorizationCodeUiv2DtoProperties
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
    /// OAuth well-known metadata endpoint
    /// </summary>
    [JsonPropertyName("oAuthUrl")]
    [MinLength(1)]
    public required string OAuthUrl { get; init; }

    /// <summary>
    /// OAuth Authorization URL for handling authorization requests
    /// </summary>
    [JsonPropertyName("authorizationUrl")]
    [MinLength(1)]
    public required string AuthorizationUrl { get; init; }

    /// <summary>
    /// OAuth Token URL for handling token requests
    /// </summary>
    [JsonPropertyName("tokenUrl")]
    [MinLength(1)]
    public required string TokenUrl { get; init; }

    /// <summary>
    /// Introspection Url of the OAuth 2.0 introspection endpoint, used to validate and obtain metadata about access tokens
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("introspectionUrl")]
    public string? IntrospectionUrl { get; init; }

    /// <summary>
    /// Indicates if Proof Key for Code Exchange (PKCE) protocol flow must be used
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPkceRequired")]
    public bool? IsPkceRequired { get; init; }

    /// <summary>
    /// The callback URL where the Authorization Server sends the Authorization Code
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("callBackUrl")]
    public string? CallBackUrl { get; init; }

    /// <summary>
    /// Redirect URL after Aembit successfully completes OAuth authorization. Only available to Tenants which are entitled - contact Aembit support if you require this functionality.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finalCallbackUrl")]
    public string? FinalCallbackUrl { get; init; }

    /// <summary>
    /// Authorization URL to be used for authorization of the Credential Provider by a privileged user
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userAuthorizationUrl")]
    public string? UserAuthorizationUrl { get; init; }

    /// <summary>
    /// State parameter to maintain state between the authorization request and callback
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public string? State { get; init; }
}
