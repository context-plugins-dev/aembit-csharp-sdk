using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models;

/// <summary>
/// Individual Access Entity Attestation Result of an Aembit Access Authorization Event
/// </summary>
public record AuthorizationEventAtttestationResultDto
{
    /// <summary>
    /// Access Entity ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

    /// <summary>
    /// Access Entity Name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Access Entity processing Result for this Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("result")]
    public string? Result { get; init; }

    /// <summary>
    /// List of matched Access Entity Identifiers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matches")]
    public IReadOnlyList<string>? Matches { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attribute")]
    public string? Attribute { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expectedValue")]
    public string? ExpectedValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expectedValues")]
    public IReadOnlyList<string>? ExpectedValues { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actualValue")]
    public string? ActualValue { get; init; }

    public virtual bool Equals(AuthorizationEventAtttestationResultDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Result.ValueEquals(other.Result)
            && Matches.ValueEquals(other.Matches)
            && Reason.ValueEquals(other.Reason)
            && Attribute.ValueEquals(other.Attribute)
            && ExpectedValue.ValueEquals(other.ExpectedValue)
            && ExpectedValues.ValueEquals(other.ExpectedValues)
            && ActualValue.ValueEquals(other.ActualValue);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Result);
        hash.AddValue(Matches);
        hash.AddValue(Reason);
        hash.AddValue(Attribute);
        hash.AddValue(ExpectedValue);
        hash.AddValue(ExpectedValues);
        hash.AddValue(ActualValue);

        return hash.ToHashCode();
    }
}
