using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models;

/// <summary>
/// Trust Provider of the Agent Controller used for attested authentication
/// </summary>
public record TrustProviderDtoAgentControllerDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public Guid? ExternalId { get; init; }

    /// <summary>
    /// Name of the Entity
    /// </summary>
    [JsonPropertyName("name")]
    [StringLength(128, MinimumLength = 1)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Description of the Entity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// True/False value that determines if this entity is Active or Disabled
    /// </summary>
    [JsonPropertyName("isActive")]
    public required bool IsActive { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<TagDto>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modifiedAt")]
    public DateTimeOffset? ModifiedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modifiedBy")]
    public string? ModifiedBy { get; init; }

    /// <summary>
    /// ID of the Resource Set in which this Access Entity exists
    /// </summary>
    [JsonPropertyName("resourceSet")]
    public required Guid ResourceSet { get; init; }

    /// <summary>
    /// Trust Provider Id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>
    /// Trust Provider Type
    /// </summary>
    [JsonPropertyName("provider")]
    [MinLength(1)]
    public required string Provider
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Trust Provider Match Rules
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchRules")]
    public IReadOnlyList<TrustProviderMatchRuleDto>? MatchRules { get; init; }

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
    /// Response to a request for Public Key Validation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publicKeyValidation")]
    public PublicKeyValidationDto? PublicKeyValidation { get; init; }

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
    /// Access Policies associated with this Trust Provider
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessPolicyCount")]
    public int? AccessPolicyCount { get; init; }

    /// <summary>
    /// Agent Controllers associated with this Trust Provider
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentControllersCount")]
    public int? AgentControllersCount { get; init; }

    /// <summary>
    /// Agent Controller IDs associated with this Trust Provider
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentControllerIds")]
    public IReadOnlyList<Guid>? AgentControllerIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isAembitTenantOidcToken")]
    public bool? IsAembitTenantOidcToken { get; init; }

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

    public virtual bool Equals(TrustProviderDtoAgentControllerDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExternalId.ValueEquals(other.ExternalId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && IsActive.ValueEquals(other.IsActive)
            && Tags.ValueEquals(other.Tags)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ModifiedAt.ValueEquals(other.ModifiedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && ModifiedBy.ValueEquals(other.ModifiedBy)
            && ResourceSet.ValueEquals(other.ResourceSet)
            && Id.ValueEquals(other.Id)
            && Provider.ValueEquals(other.Provider)
            && MatchRules.ValueEquals(other.MatchRules)
            && Certificate.ValueEquals(other.Certificate)
            && Jwks.ValueEquals(other.Jwks)
            && PublicKeyValidation.ValueEquals(other.PublicKeyValidation)
            && OidcUrl.ValueEquals(other.OidcUrl)
            && PemType.ValueEquals(other.PemType)
            && AccessPolicyCount.ValueEquals(other.AccessPolicyCount)
            && AgentControllersCount.ValueEquals(other.AgentControllersCount)
            && AgentControllerIds.ValueEquals(other.AgentControllerIds)
            && IsAembitTenantOidcToken.ValueEquals(other.IsAembitTenantOidcToken)
            && MetadataUrl.ValueEquals(other.MetadataUrl)
            && MetadataXml.ValueEquals(other.MetadataXml);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExternalId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(IsActive);
        hash.AddValue(Tags);
        hash.AddValue(CreatedAt);
        hash.AddValue(ModifiedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(ModifiedBy);
        hash.AddValue(ResourceSet);
        hash.AddValue(Id);
        hash.AddValue(Provider);
        hash.AddValue(MatchRules);
        hash.AddValue(Certificate);
        hash.AddValue(Jwks);
        hash.AddValue(PublicKeyValidation);
        hash.AddValue(OidcUrl);
        hash.AddValue(PemType);
        hash.AddValue(AccessPolicyCount);
        hash.AddValue(AgentControllersCount);
        hash.AddValue(AgentControllerIds);
        hash.AddValue(IsAembitTenantOidcToken);
        hash.AddValue(MetadataUrl);
        hash.AddValue(MetadataXml);

        return hash.ToHashCode();
    }
}
