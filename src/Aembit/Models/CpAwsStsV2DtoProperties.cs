using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record CpAwsStsV2DtoProperties
{
    /// <summary>
    /// Amazon Resource Name(ARN) for AWS IAM Role
    /// </summary>
    [JsonPropertyName("awsIAMRoleArn")]
    [MinLength(1)]
    public required string AwsIamRoleArn { get; init; }

    /// <summary>
    /// Access token lifetime (in seconds)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifetime")]
    public int? Lifetime { get; init; }
}
