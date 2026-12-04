using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Individual Note created for an Access Policy
/// </summary>
public record PolicyNoteDto
{
    /// <summary>
    /// Note added to an Access Policy by a User
    /// </summary>
    [JsonPropertyName("note")]
    [StringLength(1024, MinimumLength = 1)]
    public required string Note
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Timestamp the Note was created
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// Email address of the User who created the Access Policy Note
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }
}
