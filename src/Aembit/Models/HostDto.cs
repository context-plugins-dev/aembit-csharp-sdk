using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Host system information for Client Workload attestation
/// </summary>
public record HostDto
{
    /// <summary>
    /// Client Workload hostname
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostname")]
    public string? Hostname { get; init; }

    /// <summary>
    /// Domain name of the Client Workload host
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainName")]
    public string? DomainName { get; init; }

    /// <summary>
    /// Process information for Client Workload identification
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("process")]
    public ProcessDto? Process { get; init; }

    /// <summary>
    /// Security sensor data for enhanced Client Workload attestation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sensors")]
    public SensorsDto? Sensors { get; init; }

    /// <summary>
    /// Hardware serial number of the Client Workload system
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("systemSerialNumber")]
    public string? SystemSerialNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkInterfaces")]
    public IReadOnlyList<NetworkInterfacesDto>? NetworkInterfaces { get; init; }
}
