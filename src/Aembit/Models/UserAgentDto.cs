using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// DTO for the HTTP User Agent of an individual Aembit Audit Log
/// </summary>
public record UserAgentDto
{
    /// <summary>
    /// The browser as determined from the HTTP User Agent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("browser")]
    public string? Browser { get; init; }

    /// <summary>
    /// The operating system as determined from the HTTP User Agent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operatingSystem")]
    public string? OperatingSystem { get; init; }

    /// <summary>
    /// The raw HTTP User Agent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("raw")]
    public string? Raw { get; init; }
}
