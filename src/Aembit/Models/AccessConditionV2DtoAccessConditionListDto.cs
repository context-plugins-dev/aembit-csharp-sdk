using System.Collections.Generic;
using System.Text.Json.Serialization;
using Aembit.Models.AnyOf;

namespace Aembit.Models;

/// <summary>
/// Page of Access Conditions
/// </summary>
public record AccessConditionV2DtoAccessConditionListDto
{
    /// <summary>
    /// Page of entities
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("page")]
    public int? Page { get; init; }

    /// <summary>
    /// Number of entities requested for the current page
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("perPage")]
    public int? PerPage { get; init; }

    /// <summary>
    /// Ordering criteria used for the current page
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("order")]
    public string? Order { get; init; }

    /// <summary>
    /// HTTP Status Code of the response
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusCode")]
    public int? StatusCode { get; init; }

    /// <summary>
    /// Total number of Access Conditions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordsTotal")]
    public int? RecordsTotal { get; init; }

    /// <summary>
    /// Page of Access Conditions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessConditions")]
    public IReadOnlyList<AccessCondition>? AccessConditions { get; init; }
}
