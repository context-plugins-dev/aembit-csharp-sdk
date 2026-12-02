using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// AWS STS GetCallerIdentity request data for identity verification
/// </summary>
public record StsGetCallerIdentityDto
{
    /// <summary>
    /// HTTP headers for AWS STS GetCallerIdentity request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headers")]
    public IReadOnlyDictionary<string, string?>? Headers { get; init; }

    /// <summary>
    /// AWS region for STS GetCallerIdentity request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }
}
