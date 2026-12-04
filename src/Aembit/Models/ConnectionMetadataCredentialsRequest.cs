using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Filter values to be used if your access policy is configured with multiple credential providers
/// </summary>
public record ConnectionMetadataCredentialsRequest
{
    /// <summary>
    /// The Snowflake username to filter on
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountName")]
    public string? AccountName { get; init; }

    /// <summary>
    /// The AWS access key ID to filter on
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessKeyId")]
    public string? AccessKeyId { get; init; }

    /// <summary>
    /// The Header Name to filter on
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headerName")]
    public string? HeaderName { get; init; }

    /// <summary>
    /// The Header Value to filter on
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headerValue")]
    public string? HeaderValue { get; init; }

    /// <summary>
    /// The HTTP Body Field Path to filter on
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("httpBodyFieldPath")]
    public string? HttpBodyFieldPath { get; init; }

    /// <summary>
    /// The HTTP Body Field Value to filter on
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("httpBodyFieldValue")]
    public string? HttpBodyFieldValue { get; init; }
}
