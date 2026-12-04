using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Aembit Entity Tag Details
/// </summary>
public record TagDto
{
    /// <summary>
    /// Tag Key
    /// </summary>
    [JsonPropertyName("key")]
    [MinLength(1)]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tag Key Value
    /// </summary>
    [JsonPropertyName("value")]
    [MinLength(1)]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
