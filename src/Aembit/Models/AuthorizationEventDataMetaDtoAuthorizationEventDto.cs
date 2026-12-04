using System;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Metadata for an individual Aembit Access Authorization Event
/// </summary>
public record AuthorizationEventDataMetaDtoAuthorizationEventDto
{
    /// <summary>
    /// Remote Client IP Address of the Access Authorization Request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientIP")]
    public string? ClientIp { get; init; }

    /// <summary>
    /// Timestamp of the Access Authorization Request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>
    /// Event Type of the Access Authorization Request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventType")]
    public string? EventType { get; init; }

    /// <summary>
    /// Unique ID of the Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventId")]
    public Guid? EventId { get; init; }

    /// <summary>
    /// Resource Set ID of the Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceSetId")]
    public Guid? ResourceSetId { get; init; }

    /// <summary>
    /// Context ID of the Access Authorization Events for a single Access Authorization Request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contextId")]
    public Guid? ContextId { get; init; }

    /// <summary>
    /// Directive ID of the Access Authorization Event (if available)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("directiveId")]
    public Guid? DirectiveId { get; init; }

    /// <summary>
    /// Severity of the Access Authorization Event (e.g. Info, Warning, Error)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("severity")]
    public string? Severity { get; init; }
}
