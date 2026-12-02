using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Individual Access Policy
/// </summary>
public record GetPolicyDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public Guid? ExternalId { get; init; }

    /// <summary>
    /// Name of the Entity
    /// </summary>
    [JsonPropertyName("name")]
    [StringLength(128, MinimumLength = 1)]
    public required string Name { get; init; }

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
    /// Client Workload associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientWorkload")]
    public EntityMetaDto1? ClientWorkload { get; init; }

    /// <summary>
    /// Server Workload associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverWorkload")]
    public EntityMetaDto2? ServerWorkload { get; init; }

    /// <summary>
    /// Trust Providers associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustProviders")]
    public IReadOnlyList<EntityMetaDto>? TrustProviders { get; init; }

    /// <summary>
    /// Credential Providers associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialProviders")]
    public IReadOnlyList<EntityMetaDto>? CredentialProviders { get; init; }

    /// <summary>
    /// Access Conditions associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessConditions")]
    public IReadOnlyList<EntityMetaDto>? AccessConditions { get; init; }

    /// <summary>
    /// Content Security associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentSecurity")]
    public IReadOnlyList<EntityMetaDto>? ContentSecurity { get; init; }
}
