using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;
using Aembit.Core.Validation.Attributes;

namespace Aembit.Models;

/// <summary>
/// Integration Entity used by this Access Condition
/// </summary>
public record IntegrationDtoAccessConditionDto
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

    [JsonPropertyName("type")]
    [MinLength(1)]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("syncFrequencySeconds")]
    [Minimum(300)]
    [Maximum(3600)]
    public required int SyncFrequencySeconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSync")]
    public DateTimeOffset? LastSync { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSyncStatus")]
    public string? LastSyncStatus { get; init; }

    [JsonPropertyName("endpoint")]
    [MinLength(1)]
    public required string Endpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("integrationJSON")]
    public required IReadOnlyDictionary<string, JsonNode> IntegrationJson
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessConditionsCount")]
    public int? AccessConditionsCount { get; init; }

    public virtual bool Equals(IntegrationDtoAccessConditionDto? other)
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
            && SyncFrequencySeconds.ValueEquals(other.SyncFrequencySeconds)
            && LastSync.ValueEquals(other.LastSync)
            && LastSyncStatus.ValueEquals(other.LastSyncStatus)
            && Endpoint.ValueEquals(other.Endpoint)
            && IntegrationJson.ValueEquals(other.IntegrationJson)
            && AccessConditionsCount.ValueEquals(other.AccessConditionsCount);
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
        hash.AddValue(SyncFrequencySeconds);
        hash.AddValue(LastSync);
        hash.AddValue(LastSyncStatus);
        hash.AddValue(Endpoint);
        hash.AddValue(IntegrationJson);
        hash.AddValue(AccessConditionsCount);

        return hash.ToHashCode();
    }
}
