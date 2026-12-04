using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Validation;
using Aembit.Core.Validation.Attributes;

namespace Aembit.Models;

public record CpTypeGoogleWorkflowIdFederationV2DtoProperties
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
    /// Service account email
    /// </summary>
    [JsonPropertyName("serviceAccountEmail")]
    [MinLength(1)]
    [Format(FormatKind.Email)]
    public required string ServiceAccountEmail
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Access token lifetime (in seconds)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifetime")]
    public int? Lifetime { get; init; }
}
