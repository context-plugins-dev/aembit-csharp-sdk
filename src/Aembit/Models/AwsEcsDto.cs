using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// AWS ECS container and task metadata for workload attestation
/// </summary>
public record AwsEcsDto
{
    /// <summary>
    /// JSON string containing AWS ECS container metadata
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerMetadata")]
    public string? ContainerMetadata { get; init; }

    /// <summary>
    /// JSON string containing AWS ECS task metadata
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskMetadata")]
    public string? TaskMetadata { get; init; }
}
