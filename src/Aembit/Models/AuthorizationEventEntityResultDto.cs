using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Access Entity Result of an Aembit Access Authorization Event
/// </summary>
public record AuthorizationEventEntityResultDto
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
}
