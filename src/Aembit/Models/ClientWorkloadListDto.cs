using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Page of Client Workloads
/// </summary>
public record ClientWorkloadListDto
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusCode")]
    public int? StatusCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordsTotal")]
    public int? RecordsTotal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientWorkloads")]
    public IReadOnlyList<ClientWorkloadExternalDto>? ClientWorkloads { get; init; }
}
