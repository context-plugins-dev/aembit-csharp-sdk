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
    public required string IdentityProviderId { get; init; }

    /// <summary>
    /// Service Account ID
    /// </summary>
    [JsonPropertyName("serviceAccountId")]
    [MinLength(1)]
    [RegularExpression("^user-.+$")]
    public required string ServiceAccountId { get; init; }

    /// <summary>
    /// Audience
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("audience")]
    public string? Audience { get; init; }
}
