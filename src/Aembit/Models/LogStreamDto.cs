using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models;

/// <summary>
/// Individual Log Stream
/// </summary>
public record LogStreamDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>
    /// Log Stream Data Type (e.g. AuditLogs, etc.)
    /// </summary>
    [JsonPropertyName("dataType")]
    [MinLength(1)]
    public required string DataType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Log Stream In Progress Transaction Count
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inProgTransactionCount")]
    public int? InProgTransactionCount { get; init; }

    /// <summary>
    /// Log Stream Completed Transaction Count
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedTransactionCount")]
    public int? CompletedTransactionCount { get; init; }

    /// <summary>
    /// Log Stream Errored Transaction Count
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("erroredTransactionCount")]
    public int? ErroredTransactionCount { get; init; }

    public virtual bool Equals(LogStreamDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && ExternalId.ValueEquals(other.ExternalId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && IsActive.ValueEquals(other.IsActive)
            && Tags.ValueEquals(other.Tags)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ModifiedAt.ValueEquals(other.ModifiedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && ModifiedBy.ValueEquals(other.ModifiedBy)
            && Id.ValueEquals(other.Id)
            && DataType.ValueEquals(other.DataType)
            && InProgTransactionCount.ValueEquals(other.InProgTransactionCount)
            && CompletedTransactionCount.ValueEquals(other.CompletedTransactionCount)
            && ErroredTransactionCount.ValueEquals(other.ErroredTransactionCount);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(ExternalId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(IsActive);
        hash.AddValue(Tags);
        hash.AddValue(CreatedAt);
        hash.AddValue(ModifiedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(ModifiedBy);
        hash.AddValue(Id);
        hash.AddValue(DataType);
        hash.AddValue(InProgTransactionCount);
        hash.AddValue(CompletedTransactionCount);
        hash.AddValue(ErroredTransactionCount);

        return hash.ToHashCode();
    }
}
