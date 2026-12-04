using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Individual Match Rule to enforce during Trust Provider attestation
/// </summary>
public record TrustProviderMatchRuleDto
{
    /// <summary>
    /// Match Rule Attribute
    /// </summary>
    [JsonPropertyName("attribute")]
    [MinLength(1)]
    public required string Attribute
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Match Rule Attribute Value
    /// </summary>
    [JsonPropertyName("value")]
    [MinLength(1)]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Match Rule Attribute Key
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("key")]
    public string? Key { get; init; }
}
