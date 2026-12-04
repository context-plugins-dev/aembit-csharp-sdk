using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record ClientRequestDto
{
    [JsonPropertyName("version")]
    [MinLength(1)]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("network")]
    public required NetworkDto Network
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
