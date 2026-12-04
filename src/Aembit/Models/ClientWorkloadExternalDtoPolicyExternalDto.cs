using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models;

/// <summary>
/// Details of the Client Workload associated with this Access Policy
/// </summary>
public record ClientWorkloadExternalDtoPolicyExternalDto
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identities")]
    public IReadOnlyList<ClientWorkloadIdentityDto>? Identities { get; init; }

    /// <summary>
    /// Standalone Certificate Authority associated with this Client Workload
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("standaloneCertificateAuthority")]
    public Guid? StandaloneCertificateAuthority { get; init; }

    /// <summary>
    /// Whether SSO is enforced for MCP authorization
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enforceSso")]
    public bool? EnforceSso { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// Access Policies associated with this Client Workload
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessPolicyCount")]
    public int? AccessPolicyCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ssoIdentityProviders")]
    public IReadOnlyList<Guid>? SsoIdentityProviders { get; init; }

    public virtual bool Equals(ClientWorkloadExternalDtoPolicyExternalDto? other)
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
            && Identities.ValueEquals(other.Identities)
            && StandaloneCertificateAuthority.ValueEquals(other.StandaloneCertificateAuthority)
            && EnforceSso.ValueEquals(other.EnforceSso)
            && Type.ValueEquals(other.Type)
            && AccessPolicyCount.ValueEquals(other.AccessPolicyCount)
            && SsoIdentityProviders.ValueEquals(other.SsoIdentityProviders);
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
        hash.AddValue(Identities);
        hash.AddValue(StandaloneCertificateAuthority);
        hash.AddValue(EnforceSso);
        hash.AddValue(Type);
        hash.AddValue(AccessPolicyCount);
        hash.AddValue(SsoIdentityProviders);

        return hash.ToHashCode();
    }
}
