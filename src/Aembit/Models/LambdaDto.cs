using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// AWS Lambda function information for serverless workload attestation
/// </summary>
public record LambdaDto
{
    /// <summary>
    /// AWS Lambda function ARN
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }
}
