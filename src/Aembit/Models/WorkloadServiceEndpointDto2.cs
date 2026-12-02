using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Validation.Attributes;

namespace Aembit.Models;

/// <summary>
/// Service Endpoint of the Server Workload
/// </summary>
public record WorkloadServiceEndpointDto2
{
    /// <summary>
    /// External ID of the Service Endpoint
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// ID of the Service Endpoint
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>
    /// Hostname or IP Address
    /// </summary>
    [JsonPropertyName("host")]
    [MinLength(1)]
    public required string Host { get; init; }

    /// <summary>
    /// Application Protocol
    /// </summary>
    [JsonPropertyName("appProtocol")]
    [MinLength(1)]
    public required string AppProtocol { get; init; }

    /// <summary>
    /// Transport Protocol (e.g. TCP)
    /// </summary>
    [JsonPropertyName("transportProtocol")]
    [StringLength(3, MinimumLength = 0)]
    public required string TransportProtocol { get; init; }

    /// <summary>
    /// The target port as specified by the Client Workload
    /// </summary>
    [JsonPropertyName("requestedPort")]
    [Minimum(1)]
    [Maximum(65535)]
    public required int RequestedPort { get; init; }

    /// <summary>
    /// The TLS encryption configuration of the Client Workload
    /// </summary>
    [JsonPropertyName("requestedTls")]
    public required bool RequestedTls { get; init; }

    /// <summary>
    /// The target port to which the Agent/Proxy will communicate
    /// </summary>
    [JsonPropertyName("port")]
    [Minimum(1)]
    [Maximum(65535)]
    public required int Port { get; init; }

    /// <summary>
    /// The TLS encryption configuration which will be used by the Agent/Proxy
    /// </summary>
    [JsonPropertyName("tls")]
    public required bool Tls { get; init; }

    /// <summary>
    /// Authentication configuration
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workloadServiceAuthentication")]
    public WorkloadServiceAuthenticationDto2? WorkloadServiceAuthentication { get; init; }

    /// <summary>
    /// TLS Verification configuration for the Agent/Proxy to Server Workload connection
    /// </summary>
    [JsonPropertyName("tlsVerification")]
    [MinLength(1)]
    public required string TlsVerification { get; init; }

    /// <summary>
    /// URL Path configuration for the Client Workload to Server Workload request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("urlPath")]
    public string? UrlPath { get; init; }

    /// <summary>
    /// Static HTTP Headers to include for transmission to the Server Workload
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("httpHeaders")]
    public IReadOnlyList<StringStringKeyValuePair>? HttpHeaders { get; init; }
}
