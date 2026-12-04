using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record CpTypeOpenAiWifV2DtoProperties
{
    /// <summary>
    /// Identity Provider ID
    /// </summary>
    [JsonPropertyName("identityProviderId")]
    [MinLength(1)]
    [RegularExpression("^idp_.+$")]
    public required string IdentityProviderId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Service Account ID
    /// </summary>
    [JsonPropertyName("serviceAccountId")]
    [MinLength(1)]
    [RegularExpression("^user-.+$")]
    public required string ServiceAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Audience
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("audience")]
    public string? Audience { get; init; }
}
