using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Individual Log Stream
/// </summary>
public record LogStreamCrowdstrikeDestinationDtoProperties
{
    [JsonPropertyName("hecHostPort")]
    [MinLength(1)]
    [RegularExpression("^[a-zA-Z0-9\\-\\.]+:[0-9]{1,5}$")]
    public required string HecHostPort
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("apiKey")]
    [MinLength(1)]
    [RegularExpression("^[a-zA-Z0-9-]{32,40}$")]
    public required string ApiKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("hecSourceName")]
    [MinLength(1)]
    public required string HecSourceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tls")]
    public bool? Tls { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tlsVerification")]
    public string? TlsVerification { get; init; }
}
