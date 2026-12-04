using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record NetworkDto
{
    [JsonPropertyName("sourceIP")]
    [MinLength(1)]
    public required string SourceIp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sourcePort")]
    public required int SourcePort { get; init; }

    [JsonPropertyName("transportProtocol")]
    [MinLength(1)]
    public required string TransportProtocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("proxyPort")]
    public required int ProxyPort { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetHost")]
    public string? TargetHost { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetPort")]
    public int? TargetPort { get; init; }
}
