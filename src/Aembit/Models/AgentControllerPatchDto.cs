using System;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Patch Request DTO for individual Agent Controller
/// </summary>
public record AgentControllerPatchDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    /// <summary>
    /// New Status for the identified Agent Controller
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isActive")]
    public bool? IsActive { get; init; }

    /// <summary>
    /// New Trust Provider to use for the identified Agent Controller
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustProviderId")]
    public Guid? TrustProviderId { get; init; }
}
