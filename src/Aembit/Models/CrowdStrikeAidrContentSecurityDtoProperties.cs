using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Validation.Attributes;

namespace Aembit.Models;

/// <summary>
/// Individual Content Security
/// </summary>
public record CrowdStrikeAidrContentSecurityDtoProperties
{
    /// <summary>
    /// The encrypted API token or client secret used to authenticate with the CrowdStrike Falcon AIDR (AI Detection and Response) service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptedToken")]
    public string? EncryptedToken { get; init; }

    /// <summary>
    /// The base URL of the CrowdStrike Falcon AIDR service endpoint or API gateway.
    /// </summary>
    [JsonPropertyName("baseUrl")]
    [MinLength(1)]
    public required string BaseUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether requests should be allowed (fail-open) or blocked (fail-closed) if the CrowdStrike Falcon AIDR service is unreachable or encounters an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failOpen")]
    public bool? FailOpen { get; init; }

    /// <summary>
    /// The connection timeout in milliseconds for requests sent to the CrowdStrike Falcon AIDR service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutMs")]
    [Minimum(5000)]
    [Maximum(600000)]
    public int? TimeoutMs { get; init; }

    /// <summary>
    /// The maximum number of retry attempts for requests to the CrowdStrike Falcon AIDR service before executing the fail-open or fail-closed policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxRetries")]
    [Minimum(0)]
    [Maximum(10)]
    public int? MaxRetries { get; init; }
}
