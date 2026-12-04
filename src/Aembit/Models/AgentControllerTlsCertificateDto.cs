using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Agent Controller TLS Certificate information
/// </summary>
public record AgentControllerTlsCertificateDto
{
    /// <summary>
    /// Subject of the Certificate
    /// </summary>
    [JsonPropertyName("subject")]
    public required string Subject
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Serial Number of the Certificate
    /// </summary>
    [JsonPropertyName("serialNumber")]
    [MinLength(1)]
    public required string SerialNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Thumbprint of the Certificate
    /// </summary>
    [JsonPropertyName("thumbprint")]
    [MinLength(1)]
    public required string Thumbprint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creation Timestamp of the Certificate
    /// </summary>
    [JsonPropertyName("notBefore")]
    public required DateTimeOffset NotBefore { get; init; }

    /// <summary>
    /// Expiration Timestamp of the Certificate
    /// </summary>
    [JsonPropertyName("notAfter")]
    public required DateTimeOffset NotAfter { get; init; }

    /// <summary>
    /// Last reported Hostname for the Agent Controller
    /// </summary>
    [JsonPropertyName("hostName")]
    [MinLength(1)]
    public required string HostName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creation Timestamp for this Agent Controller TLS Certificate
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// True if the Agent Controller TLS Certificate is managed by Aembit
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isManagedByAembit")]
    public bool? IsManagedByAembit { get; init; }
}
