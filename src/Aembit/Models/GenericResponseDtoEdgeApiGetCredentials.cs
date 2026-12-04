using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// DTO for a Generic API Response
/// </summary>
public record GenericResponseDtoEdgeApiGetCredentials
{
    /// <summary>
    /// True if the API call was successful, False otherwise
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; }

    /// <summary>
    /// Message to indicate why the API call failed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// Unique identifier of the API response
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public int? Id { get; init; }
}
