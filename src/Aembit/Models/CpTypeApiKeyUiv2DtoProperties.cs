using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record CpTypeApiKeyUiv2DtoProperties
{
    /// <summary>
    /// API Key
    /// </summary>
    [JsonPropertyName("apiKey")]
    [MinLength(1)]
    public required string ApiKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
