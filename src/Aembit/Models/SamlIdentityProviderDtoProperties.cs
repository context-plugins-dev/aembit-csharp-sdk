using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Individual SSO Identity Provider
/// </summary>
public record SamlIdentityProviderDtoProperties
{
    /// <summary>
    /// SAML Entity ID of the remote SSO Identity Provider
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityId")]
    public string? EntityId { get; init; }

    /// <summary>
    /// Metadata URL of the remote SSO Identity Provider
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataUrl")]
    [RegularExpression("https://.*")]
    public string? MetadataUrl { get; init; }

    /// <summary>
    /// Metadata XML content of the remote SSO Identity Provider
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataXml")]
    public string? MetadataXml { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceProviderEntityId")]
    public string? ServiceProviderEntityId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceProviderSsoUrl")]
    public string? ServiceProviderSsoUrl { get; init; }
}
