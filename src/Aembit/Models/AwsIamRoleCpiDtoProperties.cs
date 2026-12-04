using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Validation.Attributes;

namespace Aembit.Models;

/// <summary>
/// DTO for AWS IAM Role Credential Provider Integration
/// </summary>
public record AwsIamRoleCpiDtoProperties
{
    /// <summary>
    /// ARN of the AWS IAM Role to assume for access
    /// </summary>
    [JsonPropertyName("roleArn")]
    [MinLength(1)]
    [RegularExpression("^arn:aws:iam::\\d{12}:role/[\\w+=,.@/-]+$")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lifetime of the access credentials in seconds, default is 3600 seconds (1 hour)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifetimeInSeconds")]
    [Minimum(900)]
    [Maximum(43200)]
    public int? LifetimeInSeconds { get; init; }

    /// <summary>
    /// Indicates whether to fetch and populate the ARNs of secrets on AWS Secrets Manager Value Credential Provider UI
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fetchSecretArns")]
    public bool? FetchSecretArns { get; init; }
}
