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
    public required string Audience { get; init; }

    /// <summary>
    /// Subject for the access token
    /// </summary>
    [JsonPropertyName("subject")]
    [MinLength(1)]
    public required string Subject { get; init; }

    /// <summary>
    /// Scope for the access token
    /// </summary>
    [JsonPropertyName("scope")]
    [MinLength(1)]
    public required string Scope { get; init; }

    /// <summary>
    /// Azure tenant ID
    /// </summary>
    [JsonPropertyName("azureTenant")]
    [MinLength(1)]
    public required string AzureTenant { get; init; }

    /// <summary>
    /// Azure client ID
    /// </summary>
    [JsonPropertyName("clientId")]
    [MinLength(1)]
    public required string ClientId { get; init; }
}
