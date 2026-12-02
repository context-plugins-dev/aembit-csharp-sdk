using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Validation.Attributes;

namespace Aembit.Models;

public record CpTypeVaultClientTokenV2DtoProperties
{
    /// <summary>
    /// Issuer of the Access Token
    /// </summary>
    [JsonPropertyName("issuer")]
    [MinLength(1)]
    public required string Issuer { get; init; }

    /// <summary>
    /// Subject of the Access Token
    /// </summary>
    [JsonPropertyName("subject")]
    [MinLength(1)]
    public required string Subject { get; init; }

    /// <summary>
    /// Subject type, Accepted values: 'literal', 'dynamic'
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subjectType")]
    public string? SubjectType { get; init; }

    /// <summary>
    /// Access Token(used for authentication against vault OIDC provider) Lifetime in seconds
    /// </summary>
    [JsonPropertyName("lifetime")]
    public required int Lifetime { get; init; }

    /// <summary>
    /// Custom Claims that are added to the Access Token
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customClaimNames")]
    public IReadOnlyList<JwtClaimDto>? CustomClaimNames { get; init; }

    /// <summary>
    /// Vault host
    /// </summary>
    [JsonPropertyName("vaultHost")]
    [MinLength(1)]
    public required string VaultHost { get; init; }

    /// <summary>
    /// Tls enabled/disabled when connecting to the vault instance
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tls")]
    public bool? Tls { get; init; }

    /// <summary>
    /// Port number for connecting to the vault instance
    /// </summary>
    [JsonPropertyName("port")]
    [Minimum(1)]
    [Maximum(65535)]
    public required int Port { get; init; }

    /// <summary>
    /// Vault authentication path
    /// </summary>
    [JsonPropertyName("authenticationPath")]
    [MinLength(1)]
    public required string AuthenticationPath { get; init; }

    /// <summary>
    /// Namespace to be used when connecting to the vault instance
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// User role to be used when connecting to the vault instance
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("role")]
    public string? Role { get; init; }

    /// <summary>
    /// Forwarding configuration for the vault request. Accepted values: '', 'conditional', 'unconditional'
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forwardingConfig")]
    public string? ForwardingConfig { get; init; }

    /// <summary>
    /// Specifies whether the Vault instance is accessible over a private network
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateNetworkAccess")]
    public bool? PrivateNetworkAccess { get; init; }
}
