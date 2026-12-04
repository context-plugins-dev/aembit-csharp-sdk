using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models;

public record CpTypeOAuth2ClientCredentialsUiv2DtoProperties
{
    /// <summary>
    /// OAuth Client ID
    /// </summary>
    [JsonPropertyName("clientID")]
    [MinLength(1)]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Defines how credential would be transmitted. Accepted value: 'postBody', 'authHeader'
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialStyle")]
    public string? CredentialStyle { get; init; }

    public virtual bool Equals(CpTypeOAuth2ClientCredentialsUiv2DtoProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientId.ValueEquals(other.ClientId)
            && ClientSecret.ValueEquals(other.ClientSecret)
            && Scope.ValueEquals(other.Scope)
            && CustomParameters.ValueEquals(other.CustomParameters)
            && Url.ValueEquals(other.Url)
            && CredentialStyle.ValueEquals(other.CredentialStyle);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientId);
        hash.AddValue(ClientSecret);
        hash.AddValue(Scope);
        hash.AddValue(CustomParameters);
        hash.AddValue(Url);
        hash.AddValue(CredentialStyle);

        return hash.ToHashCode();
    }
}
