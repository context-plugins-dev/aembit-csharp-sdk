using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Client Request information for an individual Aembit Access Authorization Event
/// </summary>
public record ClientRequestDto2
{
    [JsonPropertyName("version")]
    [MinLength(1)]
    public required string Version { get; init; }

    [JsonPropertyName("network")]
    public required NetworkDto Network { get; init; }
}
