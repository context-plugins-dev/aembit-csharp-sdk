using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;
using Aembit.Core.Validation.Attributes;

namespace Aembit.Models;

/// <summary>
/// Service Endpoint of the Server Workload
/// </summary>
public record WorkloadServiceEndpointDtoServerWorkloadExternalDto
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
    public required string Host
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Application Protocol
    /// </summary>
    [JsonPropertyName("appProtocol")]
    [MinLength(1)]
    public required string AppProtocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Transport Protocol (e.g. TCP)
    /// </summary>
    [JsonPropertyName("transportProtocol")]
    [StringLength(3, MinimumLength = 0)]
    public required string TransportProtocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public WorkloadServiceAuthenticationDtoWorkloadServiceEndpointDto? WorkloadServiceAuthentication { get; init; }

    /// <summary>
    /// TLS Verification configuration for the Agent/Proxy to Server Workload connection
    /// </summary>
    [JsonPropertyName("tlsVerification")]
    [MinLength(1)]
    public required string TlsVerification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    public virtual bool Equals(WorkloadServiceEndpointDtoServerWorkloadExternalDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExternalId.ValueEquals(other.ExternalId)
            && Id.ValueEquals(other.Id)
            && Host.ValueEquals(other.Host)
            && AppProtocol.ValueEquals(other.AppProtocol)
            && TransportProtocol.ValueEquals(other.TransportProtocol)
            && RequestedPort.ValueEquals(other.RequestedPort)
            && RequestedTls.ValueEquals(other.RequestedTls)
            && Port.ValueEquals(other.Port)
            && Tls.ValueEquals(other.Tls)
            && WorkloadServiceAuthentication.ValueEquals(other.WorkloadServiceAuthentication)
            && TlsVerification.ValueEquals(other.TlsVerification)
            && UrlPath.ValueEquals(other.UrlPath)
            && HttpHeaders.ValueEquals(other.HttpHeaders);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExternalId);
        hash.AddValue(Id);
        hash.AddValue(Host);
        hash.AddValue(AppProtocol);
        hash.AddValue(TransportProtocol);
        hash.AddValue(RequestedPort);
        hash.AddValue(RequestedTls);
        hash.AddValue(Port);
        hash.AddValue(Tls);
        hash.AddValue(WorkloadServiceAuthentication);
        hash.AddValue(TlsVerification);
        hash.AddValue(UrlPath);
        hash.AddValue(HttpHeaders);

        return hash.ToHashCode();
    }
}
