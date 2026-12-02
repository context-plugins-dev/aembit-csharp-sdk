using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record NetworkInterfacesDto
{
    /// <summary>
    /// Name of the network interface
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// MAC address of the network interface
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("macAddress")]
    public string? MacAddress { get; init; }

    /// <summary>
    /// List of IPv4 addresses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipv4Addresses")]
    public IReadOnlyList<string>? Ipv4Addresses { get; init; }

    /// <summary>
    /// List of IPv6 addresses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipv6Addresses")]
    public IReadOnlyList<string>? Ipv6Addresses { get; init; }
}
