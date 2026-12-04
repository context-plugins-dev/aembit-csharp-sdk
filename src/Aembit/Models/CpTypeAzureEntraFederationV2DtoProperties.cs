using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record CpTypeAzureEntraFederationV2DtoProperties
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
    /// Subject for the access token
    /// </summary>
    [JsonPropertyName("subject")]
    [MinLength(1)]
    public required string Subject
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Scope for the access token
    /// </summary>
    [JsonPropertyName("scope")]
    [MinLength(1)]
    public required string Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Azure tenant ID
    /// </summary>
    [JsonPropertyName("azureTenant")]
    [MinLength(1)]
    public required string AzureTenant
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Azure client ID
    /// </summary>
    [JsonPropertyName("clientId")]
    [MinLength(1)]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
