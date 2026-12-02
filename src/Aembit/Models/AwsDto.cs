using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// AWS-specific attestation data for Client Workload identification
/// </summary>
public record AwsDto
{
    /// <summary>
    /// Base64-encoded AWS instance identity document
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceIdentityDocument")]
    public string? InstanceIdentityDocument { get; init; }

    /// <summary>
    /// Base64-encoded signature for AWS instance identity document verification
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceIdentityDocumentSignature")]
    public string? InstanceIdentityDocumentSignature { get; init; }

    /// <summary>
    /// AWS Lambda function information for serverless workload attestation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambda")]
    public LambdaDto? Lambda { get; init; }

    /// <summary>
    /// AWS ECS container and task metadata for workload attestation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecs")]
    public AwsEcsDto? Ecs { get; init; }

    /// <summary>
    /// AWS STS GetCallerIdentity request data for identity verification
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stsGetCallerIdentity")]
    public StsGetCallerIdentityDto? StsGetCallerIdentity { get; init; }
}
