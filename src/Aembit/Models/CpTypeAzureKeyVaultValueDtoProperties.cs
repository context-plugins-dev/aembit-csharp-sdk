using System;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record CpTypeAzureKeyVaultValueDtoProperties
{
    /// <summary>
    /// The first secret. Used when specifying a single key or a key representing a username when working with a username/password pair.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretName1")]
    public string? SecretName1 { get; init; }

    /// <summary>
    /// The second secret. Used when specifying a password when working with a username/password pair.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretName2")]
    public string? SecretName2 { get; init; }

    /// <summary>
    /// ID of the Azure Entra Federation Credential Provider Integration with which this Azure Key Vault Value Credential is associated
    /// </summary>
    [JsonPropertyName("credentialProviderIntegrationExternalId")]
    public required Guid CredentialProviderIntegrationExternalId { get; init; }

    /// <summary>
    /// Indicates if the Azure Key Vault Value Credential should be accessed over a private network
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateNetworkAccess")]
    public bool? PrivateNetworkAccess { get; init; }
}
