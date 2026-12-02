using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Validation.Attributes;

namespace Aembit.Models;

/// <summary>
/// Individual Log Stream
/// </summary>
public record LogStreamGcsBucketDestinationDtoProperties
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gcsBucketName")]
    [RegularExpression("(^[a-z\\-_\\d]{3,63}$)|(^(?=.*\\.)[a-z\\-\\._\\d]{3,222}$)")]
    public string? GcsBucketName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gcsPathPrefix")]
    [StringLength(256, MinimumLength = 0)]
    [RegularExpression("^[^\\#\\[\\]\\*\\?\\:\\\"\\<\\>\\|]*$")]
    public string? GcsPathPrefix { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("audience")]
    [StringLength(256, MinimumLength = 0)]
    public string? Audience { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAccountEmail")]
    [StringLength(90, MinimumLength = 0)]
    public string? ServiceAccountEmail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenLifetime")]
    [Minimum(15)]
    [Maximum(3600)]
    public int? TokenLifetime { get; init; }
}
