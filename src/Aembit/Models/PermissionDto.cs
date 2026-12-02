using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Individual Permission details
/// </summary>
public record PermissionDto
{
    /// <summary>
    /// Name of the Permission Target
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// True if this permission allows access to Read the Permission Target, False otherwise
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("read")]
    public bool? Read { get; init; }

    /// <summary>
    /// True if this permission allows access to Write the Permission Target, False otherwise
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("write")]
    public bool? Write { get; init; }

    /// <summary>
    /// True if this permission allows access to Write the Permission Target, False otherwise
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isWritable")]
    public bool? IsWritable { get; init; }

    /// <summary>
    /// True if this permission allows access to Read the Permission Target, False otherwise
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isReadable")]
    public bool? IsReadable { get; init; }

    /// <summary>
    /// Description of the Permission level
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessLevel")]
    public string? AccessLevel { get; init; }
}
