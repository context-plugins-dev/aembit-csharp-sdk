using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Agent Controller Tag key and value
/// </summary>
public record AgentControllerTagDto
{
    /// <summary>
    /// Key for the Agent Controller Tag
    /// </summary>
    [JsonPropertyName("key")]
    [MinLength(1)]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Value for the Agent Controller Tag
    /// </summary>
    [JsonPropertyName("value")]
    [MinLength(1)]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
