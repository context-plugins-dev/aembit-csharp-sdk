using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// OAuth2-style access token response with expiration details
/// </summary>
public record TokenDto
{
    /// <summary>
    /// Bearer token for authenticating subsequent API requests
    /// </summary>
    [JsonPropertyName("accessToken")]
    [MinLength(1)]
    public required string AccessToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Refresh token to obtain new access tokens for future API authentication requests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("refreshToken")]
    public string? RefreshToken { get; init; }

    /// <summary>
    /// Token type, typically 'Bearer' for OAuth2-style tokens
    /// </summary>
    [JsonPropertyName("tokenType")]
    [MinLength(1)]
    public required string TokenType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Token expiration time in seconds from issuance
    /// </summary>
    [JsonPropertyName("expiresIn")]
    public required int ExpiresIn { get; init; }
}
