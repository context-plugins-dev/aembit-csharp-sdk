using System;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// DTO for an individual Aembit Audit Log
/// </summary>
public record AuditLogDto
{
    /// <summary>
    /// ID of an Aembit Audit Log
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public Guid? ExternalId { get; init; }

    /// <summary>
    /// Resource Set ID of an Aembit Audit Log
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceSetId")]
    public Guid? ResourceSetId { get; init; }

    /// <summary>
    /// Category of an Aembit Audit Log (e.g. Users, AccessPolicies, Workloads, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public string? Category { get; init; }

    /// <summary>
    /// Actor DTO of an Aembit Audit Log
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actor")]
    public AuditActorDtoAuditLogDto? Actor { get; init; }

    /// <summary>
    /// Activity of an Aembit Audit Log
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activity")]
    public string? Activity { get; init; }

    /// <summary>
    /// Target of an Aembit Audit Log
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("target")]
    public string? Target { get; init; }

    /// <summary>
    /// Remote Client DTO of an Aembit Audit Log
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("client")]
    public AuditClientDtoAuditLogDto? Client { get; init; }

    /// <summary>
    /// Outcome DTO of an Aembit Audit Log
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome")]
    public AuditOutcomeDtoAuditLogDto? Outcome { get; init; }

    /// <summary>
    /// Attestation Result DTO for an AgentController of an Aembit Audit Log
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustProvider")]
    public EventResultDtoAuditLogDto? TrustProvider { get; init; }

    /// <summary>
    /// Severity of an Aembit Audit Log
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("severity")]
    public string? Severity { get; init; }

    /// <summary>
    /// Timestamp of when this Aembit Audit Log was created
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }
}
