using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Patch request for an Access Policy
/// </summary>
public record PatchPolicyV2Dto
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
    /// Client Workload associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientWorkload")]
    public Guid? ClientWorkload { get; init; }

    /// <summary>
    /// Server Workload associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverWorkload")]
    public Guid? ServerWorkload { get; init; }

    /// <summary>
    /// Credential Providers associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialProviders")]
    public IReadOnlyList<PolicyCredentialMappingDto>? CredentialProviders { get; init; }

    /// <summary>
    /// Trust Providers associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustProviders")]
    public IReadOnlyList<Guid>? TrustProviders { get; init; }

    /// <summary>
    /// Access Conditions associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessConditions")]
    public IReadOnlyList<Guid>? AccessConditions { get; init; }

    /// <summary>
    /// Content Security associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentSecurity")]
    public IReadOnlyList<Guid>? ContentSecurity { get; init; }
}
