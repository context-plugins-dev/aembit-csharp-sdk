using System.Text.Json.Serialization;
using Aembit.Models.Enums;

namespace Aembit.Models;

/// <summary>
/// Target resource details for which the credential is being requested. These fields are used to match the request against your configured Access Policies.
/// </summary>
public record ServerWorkloadDetails
{
    /// <summary>
    /// The protocol used to connect to the target resource. Default is TCP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transportProtocol")]
    public TransportProtocolServerWorkloadDetails? TransportProtocol { get; init; }

    /// <summary>
    /// The hostname, IP address, or FQDN of the target resource
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("host")]
    public string? Host { get; init; }

    /// <summary>
    /// The port number of the target resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("port")]
    public int? Port { get; init; }
}
