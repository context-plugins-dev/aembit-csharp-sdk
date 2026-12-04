using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// HTTP User Agent of the remote client
/// </summary>
public record UserAgentDtoAuditClientDto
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
