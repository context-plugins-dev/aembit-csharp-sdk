using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// DTO of an individual Agent Controller Device Code
/// </summary>
public record AgentControllerDeviceCodeDto
{
    /// <summary>
    /// One time use OAuth 2 Device Code for use during AgentController deployment and registration
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("device_code")]
    public string? DeviceCode { get; init; }
}
