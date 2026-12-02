using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Process information for Client Workload identification
/// </summary>
public record ProcessDto
{
    /// <summary>
    /// Process name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Process identifier (PID)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pid")]
    public int? Pid { get; init; }

    /// <summary>
    /// User identifier running the process
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userId")]
    public int? UserId { get; init; }

    /// <summary>
    /// Username running the process
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userName")]
    public string? UserName { get; init; }

    /// <summary>
    /// Executable file path of the process
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exePath")]
    public string? ExePath { get; init; }

    /// <summary>
    /// Command line running the process
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commandLine")]
    public string? CommandLine { get; init; }

    /// <summary>
    /// Executable hash of the process
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exeHash")]
    public string? ExeHash { get; init; }
}
