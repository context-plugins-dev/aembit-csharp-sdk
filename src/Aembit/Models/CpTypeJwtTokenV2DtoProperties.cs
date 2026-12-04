using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record CpTypeJwtTokenV2DtoProperties
{
    /// <summary>
    /// Token configuration type. Accepted value: 'snowflake'
    /// </summary>
    [JsonPropertyName("tokenConfiguration")]
    [MinLength(1)]
    public required string TokenConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Access token lifetime (in seconds)
    /// </summary>
    [JsonPropertyName("lifetime")]
    public required int Lifetime { get; init; }

    /// <summary>
    /// Token signing algorithm. Accepted value: 'RS256'
    /// </summary>
    [JsonPropertyName("algorithmType")]
    [MinLength(1)]
    public required string AlgorithmType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Issuer of the access token
    /// </summary>
    [JsonPropertyName("issuer")]
    [MinLength(1)]
    public required string Issuer
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Subject of the access token
    /// </summary>
    [JsonPropertyName("subject")]
    [MinLength(1)]
    public required string Subject
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keyContent")]
    public string? KeyContent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateKey")]
    public string? PrivateKey { get; init; }
}
