using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models;

/// <summary>
/// Patch request for an individual Trust Provider
/// </summary>
public record TrustProviderPatchDto
{
    /// <summary>
    /// New Name for the identified entity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [MaxLength(128)]
    public string? Name { get; init; }

    /// <summary>
    /// New Description for the identified entity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// New Status for the identified entity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isActive")]
    public bool? IsActive { get; init; }

    /// <summary>
    /// New Tags for the identified entity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<TagDto>? Tags { get; init; }

    /// <summary>
    /// Trust Provider Type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provider")]
    public string? Provider { get; init; }

    /// <summary>
    /// Trust Provider Match Rules
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchRules")]
    public IReadOnlyList<TrustProviderMatchRuleDto>? MatchRules { get; init; }

    /// <summary>
    /// OIDC URL to use for retrieving JWKS Public Keys
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oidcUrl")]
    public string? OidcUrl { get; init; }

    /// <summary>
    /// PEM Input Type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pemType")]
    public string? PemType { get; init; }

    /// <summary>
    /// Trust Provider Certificate or Public Key for cryptographic attestation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificate")]
    public string? Certificate { get; init; }

    /// <summary>
    /// Jwks Content for cryptographic attestation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jwks")]
    public string? Jwks { get; init; }

    /// <summary>
    /// Symmetric Key
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("symmetricKey")]
    public string? SymmetricKey { get; init; }

    /// <summary>
    /// Response to a request for Public Key Validation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publicKeyValidation")]
    public PublicKeyValidationDto? PublicKeyValidation { get; init; }

    /// <summary>
    /// Metadata URL of the remote SSO Identity Provider
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataUrl")]
    [RegularExpression("https://.*")]
    public string? MetadataUrl { get; init; }

    /// <summary>
    /// Metadata XML content of the remote SSO Identity Provider
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataXml")]
    public string? MetadataXml { get; init; }

    public virtual bool Equals(TrustProviderPatchDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && IsActive.ValueEquals(other.IsActive)
            && Tags.ValueEquals(other.Tags)
            && Provider.ValueEquals(other.Provider)
            && MatchRules.ValueEquals(other.MatchRules)
            && OidcUrl.ValueEquals(other.OidcUrl)
            && PemType.ValueEquals(other.PemType)
            && Certificate.ValueEquals(other.Certificate)
            && Jwks.ValueEquals(other.Jwks)
            && SymmetricKey.ValueEquals(other.SymmetricKey)
            && PublicKeyValidation.ValueEquals(other.PublicKeyValidation)
            && MetadataUrl.ValueEquals(other.MetadataUrl)
            && MetadataXml.ValueEquals(other.MetadataXml);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(IsActive);
        hash.AddValue(Tags);
        hash.AddValue(Provider);
        hash.AddValue(MatchRules);
        hash.AddValue(OidcUrl);
        hash.AddValue(PemType);
        hash.AddValue(Certificate);
        hash.AddValue(Jwks);
        hash.AddValue(SymmetricKey);
        hash.AddValue(PublicKeyValidation);
        hash.AddValue(MetadataUrl);
        hash.AddValue(MetadataXml);

        return hash.ToHashCode();
    }
}
