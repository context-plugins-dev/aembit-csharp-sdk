using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Models.Enums;

namespace Aembit.Models;

/// <summary>
/// Access Policy Credential Mappings
/// </summary>
public record PolicyCredentialMappingDto
{
    /// <summary>
    /// CredentialProviderId
    /// </summary>
    [JsonPropertyName("credentialProviderId")]
    public required Guid CredentialProviderId { get; init; }

    /// <summary>
    /// Mapping Type
    /// </summary>
    [JsonPropertyName("mappingType")]
    public required PolicyCredentialProviderMappingTypesPolicyCredentialMappingDto MappingType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// AWS Access Key Id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessKeyId")]
    [MaxLength(256)]
    [RegularExpression("^[A-Z0-9]*$")]
    public string? AccessKeyId { get; init; }

    /// <summary>
    /// Snowflake Username
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountName")]
    [MaxLength(256)]
    [RegularExpression("^[\\p{L}a-zA-Z0-9][\\p{L}a-zA-Z0-9._-]*$")]
    public string? AccountName { get; init; }

    /// <summary>
    /// Header Name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headerName")]
    [MaxLength(256)]
    [RegularExpression("^[\\p{L}a-zA-Z0-9][\\p{L}a-zA-Z0-9._-]*$")]
    public string? HeaderName { get; init; }

    /// <summary>
    /// Header Value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headerValue")]
    [MaxLength(256)]
    [RegularExpression("^[\\p{L}a-zA-Z0-9][\\p{L}a-zA-Z0-9._-]*$")]
    public string? HeaderValue { get; init; }

    /// <summary>
    /// HttpBody Field Path
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("httpbodyFieldPath")]
    [MaxLength(256)]
    [RegularExpression("^[\\p{L}a-zA-Z0-9][\\p{L}a-zA-Z0-9._-]*$")]
    public string? HttpbodyFieldPath { get; init; }

    /// <summary>
    /// HttpBody Field Value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("httpbodyFieldValue")]
    [MaxLength(256)]
    [RegularExpression("^[\\p{L}a-zA-Z0-9][\\p{L}a-zA-Z0-9._-]*$")]
    public string? HttpbodyFieldValue { get; init; }
}
