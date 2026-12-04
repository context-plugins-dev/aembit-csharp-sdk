using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models;

/// <summary>
/// Credential Provider associated with this Access Policy
/// </summary>
public record CredentialProviderDtoPolicyExternalDto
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
    /// Credential Provider Type (e.g. oauth-client-credential, username-password, etc.)
    /// </summary>
    [JsonPropertyName("type")]
    [MinLength(1)]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Credential Provider Role for use with Aembit Access Token type Credential Providers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleId")]
    public Guid? RoleId { get; init; }

    /// <summary>
    /// The Lifetime of a Credential Provider's credential value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifetimeTimeSpanSeconds")]
    public int? LifetimeTimeSpanSeconds { get; init; }

    /// <summary>
    /// The expiration timestamp for a Credential Provider's credential value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifetimeExpiration")]
    public DateTimeOffset? LifetimeExpiration { get; init; }

    /// <summary>
    /// JSON representation of the Credential Provider configuration details
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerDetailJSON")]
    public string? ProviderDetailJson { get; init; }

    /// <summary>
    /// Access Policies associated with this Credential Provider
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessPolicyCount")]
    public int? AccessPolicyCount { get; init; }

    public virtual bool Equals(CredentialProviderDtoPolicyExternalDto? other)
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
            && Type.ValueEquals(other.Type)
            && RoleId.ValueEquals(other.RoleId)
            && LifetimeTimeSpanSeconds.ValueEquals(other.LifetimeTimeSpanSeconds)
            && LifetimeExpiration.ValueEquals(other.LifetimeExpiration)
            && ProviderDetailJson.ValueEquals(other.ProviderDetailJson)
            && AccessPolicyCount.ValueEquals(other.AccessPolicyCount);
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
        hash.AddValue(Type);
        hash.AddValue(RoleId);
        hash.AddValue(LifetimeTimeSpanSeconds);
        hash.AddValue(LifetimeExpiration);
        hash.AddValue(ProviderDetailJson);
        hash.AddValue(AccessPolicyCount);

        return hash.ToHashCode();
    }
}
