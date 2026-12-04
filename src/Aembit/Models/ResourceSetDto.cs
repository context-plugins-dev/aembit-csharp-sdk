using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models;

/// <summary>
/// Individual Resource Set
/// </summary>
public record ResourceSetDto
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
    /// Server Workloads associated with this Resource Set
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverWorkloadCount")]
    public int? ServerWorkloadCount { get; init; }

    /// <summary>
    /// Client Workloads associated with this Resource Set
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientWorkloadCount")]
    public int? ClientWorkloadCount { get; init; }

    /// <summary>
    /// Access Policies associated with this Resource Set
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessPolicyCount")]
    public int? AccessPolicyCount { get; init; }

    /// <summary>
    /// Trust Providers associated with this Resource Set
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustProviderCount")]
    public int? TrustProviderCount { get; init; }

    /// <summary>
    /// Access Conditions associated with this Resource Set
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessConditionCount")]
    public int? AccessConditionCount { get; init; }

    /// <summary>
    /// Credential Providers associated with this Resource Set
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialProviderCount")]
    public int? CredentialProviderCount { get; init; }

    /// <summary>
    /// Roles associated with this Resource Set
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roles")]
    public IReadOnlyList<Guid>? Roles { get; init; }

    /// <summary>
    /// Details of the Roles associated with this Resource Set
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rolesDetails")]
    public IReadOnlyList<RoleDto>? RolesDetails { get; init; }

    /// <summary>
    /// Users associated with this Resource Set
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("users")]
    public IReadOnlyList<string>? Users { get; init; }

    /// <summary>
    /// Standalone Certificate Authority associated with this Resource Set
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("standaloneCertificateAuthority")]
    public Guid? StandaloneCertificateAuthority { get; init; }

    public virtual bool Equals(ResourceSetDto? other)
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
            && ServerWorkloadCount.ValueEquals(other.ServerWorkloadCount)
            && ClientWorkloadCount.ValueEquals(other.ClientWorkloadCount)
            && AccessPolicyCount.ValueEquals(other.AccessPolicyCount)
            && TrustProviderCount.ValueEquals(other.TrustProviderCount)
            && AccessConditionCount.ValueEquals(other.AccessConditionCount)
            && CredentialProviderCount.ValueEquals(other.CredentialProviderCount)
            && Roles.ValueEquals(other.Roles)
            && RolesDetails.ValueEquals(other.RolesDetails)
            && Users.ValueEquals(other.Users)
            && StandaloneCertificateAuthority.ValueEquals(other.StandaloneCertificateAuthority);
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
        hash.AddValue(ServerWorkloadCount);
        hash.AddValue(ClientWorkloadCount);
        hash.AddValue(AccessPolicyCount);
        hash.AddValue(TrustProviderCount);
        hash.AddValue(AccessConditionCount);
        hash.AddValue(CredentialProviderCount);
        hash.AddValue(Roles);
        hash.AddValue(RolesDetails);
        hash.AddValue(Users);
        hash.AddValue(StandaloneCertificateAuthority);

        return hash.ToHashCode();
    }
}
