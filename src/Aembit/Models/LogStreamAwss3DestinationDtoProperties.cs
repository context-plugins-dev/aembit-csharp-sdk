using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Individual Log Stream
/// </summary>
public record LogStreamAwss3DestinationDtoProperties
{
    [JsonPropertyName("s3BucketRegion")]
    [StringLength(30, MinimumLength = 8)]
    [RegularExpression("^[a-z\\-\\d]+$")]
    public required string S3BucketRegion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("s3BucketName")]
    [StringLength(63, MinimumLength = 3)]
    [RegularExpression("^[a-z\\d]+[a-z\\-\\.\\d]*[a-z\\d]+$")]
    public required string S3BucketName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3PathPrefix")]
    [StringLength(800, MinimumLength = 3)]
    [RegularExpression("^[^\\\\\\{\\}\\^\\%`\"'~#\\[\\]\\>\\<\\|\\\\\\x80-\\xff]*$")]
    public string? S3PathPrefix { get; init; }
}
