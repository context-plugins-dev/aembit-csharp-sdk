using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// DTO of an individual Agent Controller for Agent Proxy management
/// </summary>
public record AgentControllerDto
{
    /// <summary>
    /// ID of the Agent Controller
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>
    /// ID of the Agent Controller
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public Guid? ExternalId { get; init; }

    /// <summary>
    /// Agent Controller creation Timestamp
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// Last reported software version of the Agent Controller
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    /// <summary>
    /// Active status of the Agent Controller
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isActive")]
    public bool? IsActive { get; init; }

    /// <summary>
    /// Name of the Agent Controller
    /// </summary>
    [JsonPropertyName("name")]
    [StringLength(128, MinimumLength = 1)]
    public required string Name { get; init; }

    /// <summary>
    /// Description of the Agent Controller
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Tags assigned to the Agent Controller
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<AgentControllerTagDto>? Tags { get; init; }

    /// <summary>
    /// TLS Certificates associated with the Agent Controller
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tlsCertificates")]
    public IReadOnlyList<AgentControllerTlsCertificateDto>? TlsCertificates { get; init; }

    /// <summary>
    /// Trust Provider ID of the Agent Controller used for attested authentication
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustProviderId")]
    public Guid? TrustProviderId { get; init; }

    /// <summary>
    /// Trust Provider of the Agent Controller used for attested authentication
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustProvider")]
    public TrustProviderDto2? TrustProvider { get; init; }

    /// <summary>
    /// Agent Controller modification Timestamp
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modifiedAt")]
    public DateTimeOffset? ModifiedAt { get; init; }

    /// <summary>
    /// Recently reported Agent Controller Health Status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isHealthy")]
    public bool? IsHealthy { get; init; }

    /// <summary>
    /// Last Reported Agent Controller Uptime (in seconds)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastReportedUptime")]
    public long? LastReportedUptime { get; init; }

    /// <summary>
    /// Last Reported Agent Controller Health Time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastReportedHealthTime")]
    public DateTimeOffset? LastReportedHealthTime { get; init; }

    /// <summary>
    /// Allowed TLS Hostname for Aembit Managed TLS
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedTlsHostname")]
    [MaxLength(256)]
    public string? AllowedTlsHostname { get; init; }
}
