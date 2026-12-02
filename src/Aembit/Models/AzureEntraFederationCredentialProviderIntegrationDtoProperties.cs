using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Individual Credential Provider Integration
/// </summary>
public record AzureEntraFederationCredentialProviderIntegrationDtoProperties
{
    /// <summary>
    /// Audience of the federated OIDC token to authenticate against Azure Entra ID
    /// </summary>
    [JsonPropertyName("audience")]
    [MinLength(1)]
    [RegularExpression("^\\S+$")]
    public required string Audience { get; init; }

    /// <summary>
    /// Subject of the federated OIDC token to authenticate against Azure Entra ID
    /// </summary>
    [JsonPropertyName("subject")]
    [MinLength(1)]
    public required string Subject { get; init; }

    /// <summary>
    /// Tenant ID of the Azure Entra ID to authenticate against Azure Key Vault
    /// </summary>
    [JsonPropertyName("azureTenant")]
    [MinLength(1)]
    [RegularExpression("^[0-9a-fA-F]{8}-([0-9a-fA-F]{4}-){3}[0-9a-fA-F]{12}$")]
    public required string AzureTenant { get; init; }

    /// <summary>
    /// Client ID of the Azure application to authenticate against Azure Key Vault
    /// </summary>
    [JsonPropertyName("clientId")]
    [MinLength(1)]
    [RegularExpression("^[0-9a-fA-F]{8}-([0-9a-fA-F]{4}-){3}[0-9a-fA-F]{12}$")]
    public required string ClientId { get; init; }

    /// <summary>
    /// Name of the Azure Key Vault to fetch secrets from
    /// </summary>
    [JsonPropertyName("keyVaultName")]
    [MinLength(1)]
    [RegularExpression("^[a-zA-Z](?!.*--)[a-zA-Z0-9-]{1,22}[a-zA-Z0-9]$")]
    public required string KeyVaultName { get; init; }

    /// <summary>
    /// Indicates whether to fetch and populate the names of secrets on Azure Key Vault Value Credential Provider UI
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fetchSecretNames")]
    public bool? FetchSecretNames { get; init; }
}
