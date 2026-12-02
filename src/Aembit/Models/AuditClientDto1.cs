using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Remote Client DTO of an Aembit Audit Log
/// </summary>
public record AuditClientDto1
{
    /// <summary>
    /// IP Address of the remote client
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipAddress")]
    public string? IpAddress { get; init; }

    /// <summary>
    /// HTTP User Agent of the remote client
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userAgent")]
    public UserAgentDto2? UserAgent { get; init; }
}
