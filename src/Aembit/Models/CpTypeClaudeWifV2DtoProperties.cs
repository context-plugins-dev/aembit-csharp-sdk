using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Validation.Attributes;

namespace Aembit.Models;

public record CpTypeClaudeWifV2DtoProperties
{
    /// <summary>
    /// Federation Rule ID
    /// </summary>
    [JsonPropertyName("federationRuleId")]
    [MinLength(1)]
    [RegularExpression("^fdrl_.+$")]
    public required string FederationRuleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Organization ID
    /// </summary>
    [JsonPropertyName("organizationId")]
    [MinLength(1)]
    [RegularExpression("^[0-9a-f]{8}-([0-9a-f]{4}-){3}[0-9a-f]{12}$")]
    public required string OrganizationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Service Account ID
    /// </summary>
    [JsonPropertyName("serviceAccountId")]
    [MinLength(1)]
    [RegularExpression("^svac_.+$")]
    public required string ServiceAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Workspace ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaceId")]
    [RegularExpression("^wrkspc_.+$")]
    public string? WorkspaceId { get; init; }

    /// <summary>
    /// Audience
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("audience")]
    public string? Audience { get; init; }

    /// <summary>
    /// Scope
    /// </summary>
    [JsonPropertyName("scope")]
    [MinLength(1)]
    public required string Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Access token lifetime (in seconds)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifetime")]
    [Minimum(300)]
    [Maximum(43200)]
    public int? Lifetime { get; init; }
}
