using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record CpTypeAembitAccessTokenV2DtoProperties
{
    /// <summary>
    /// Audience for the access token
    /// </summary>
    [JsonPropertyName("audience")]
    [MinLength(1)]
    public required string Audience
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Aembit Role Id
    /// </summary>
    [JsonPropertyName("roleId")]
    public required Guid RoleId { get; init; }

    /// <summary>
    /// Access token lifetime (in seconds)
    /// </summary>
    [JsonPropertyName("lifetimeInSeconds")]
    public required int LifetimeInSeconds { get; init; }

    /// <summary>
    /// Absolute Lifetime of the Refresh Token. Setting a value indicates Refresh Token Support will be enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("absoluteTokenLifetime")]
    public int? AbsoluteTokenLifetime { get; init; }
}
