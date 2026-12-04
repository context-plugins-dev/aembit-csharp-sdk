using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Client Request information for an individual Aembit Access Authorization Event
/// </summary>
public record ClientRequestDtoAuthorizationEventDto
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
