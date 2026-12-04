using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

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

    public virtual bool Equals(NetworkInterfacesDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && MacAddress.ValueEquals(other.MacAddress)
            && Ipv4Addresses.ValueEquals(other.Ipv4Addresses)
            && Ipv6Addresses.ValueEquals(other.Ipv6Addresses);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(MacAddress);
        hash.AddValue(Ipv4Addresses);
        hash.AddValue(Ipv6Addresses);

        return hash.ToHashCode();
    }
}
