using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models;

/// <summary>
/// Individual Access Policy
/// </summary>
public record PolicyDto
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
    /// Credential Provider associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialProvider")]
    public Guid? CredentialProvider { get; init; }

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

    /// <summary>
    /// Client Workload associated with this Access Policy
    /// </summary>
    [JsonPropertyName("clientWorkload")]
    public required Guid ClientWorkload { get; init; }

    /// <summary>
    /// Server Workload associated with this Access Policy
    /// </summary>
    [JsonPropertyName("serverWorkload")]
    public required Guid ServerWorkload { get; init; }

    /// <summary>
    /// Details of the Client Workload associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientWorkloadDetails")]
    public WorkloadExternalDtoPolicyDtoVariantEvtsdy? ClientWorkloadDetails { get; init; }

    /// <summary>
    /// Details of the Server Workload associated with this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverWorkloadDetails")]
    public WorkloadExternalDtoPolicyDto? ServerWorkloadDetails { get; init; }

    /// <summary>
    /// Policy Notes for this Access Policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyNotes")]
    public IReadOnlyList<PolicyNoteDto>? PolicyNotes { get; init; }

    public virtual bool Equals(PolicyDto? other)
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
            && CredentialProvider.ValueEquals(other.CredentialProvider)
            && TrustProviders.ValueEquals(other.TrustProviders)
            && AccessConditions.ValueEquals(other.AccessConditions)
            && ContentSecurity.ValueEquals(other.ContentSecurity)
            && ClientWorkload.ValueEquals(other.ClientWorkload)
            && ServerWorkload.ValueEquals(other.ServerWorkload)
            && ClientWorkloadDetails.ValueEquals(other.ClientWorkloadDetails)
            && ServerWorkloadDetails.ValueEquals(other.ServerWorkloadDetails)
            && PolicyNotes.ValueEquals(other.PolicyNotes);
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
        hash.AddValue(CredentialProvider);
        hash.AddValue(TrustProviders);
        hash.AddValue(AccessConditions);
        hash.AddValue(ContentSecurity);
        hash.AddValue(ClientWorkload);
        hash.AddValue(ServerWorkload);
        hash.AddValue(ClientWorkloadDetails);
        hash.AddValue(ServerWorkloadDetails);
        hash.AddValue(PolicyNotes);

        return hash.ToHashCode();
    }
}
