using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Authentication configuration for a Server Workload
/// </summary>
public record WorkloadServiceAuthenticationDto
{
    /// <summary>
    /// Authentication Method
    /// </summary>
    [JsonPropertyName("method")]
    [MinLength(1)]
    public required string Method { get; init; }

    /// <summary>
    /// Authentication Scheme
    /// </summary>
    [JsonPropertyName("scheme")]
    [MinLength(1)]
    public required string Scheme { get; init; }

    /// <summary>
    /// Authentication Configuration
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("config")]
    public string? Config { get; init; }
}
