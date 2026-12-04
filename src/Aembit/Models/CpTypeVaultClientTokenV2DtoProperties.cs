using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;
using Aembit.Core.Validation.Attributes;

namespace Aembit.Models;

public record CpTypeVaultClientTokenV2DtoProperties
{
    /// <summary>
    /// Issuer of the Access Token
    /// </summary>
    [JsonPropertyName("issuer")]
    [MinLength(1)]
    public required string Issuer
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Subject of the Access Token
    /// </summary>
    [JsonPropertyName("subject")]
    [MinLength(1)]
    public required string Subject
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public required string VaultHost
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public required string AuthenticationPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    public virtual bool Equals(CpTypeVaultClientTokenV2DtoProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Issuer.ValueEquals(other.Issuer)
            && Subject.ValueEquals(other.Subject)
            && SubjectType.ValueEquals(other.SubjectType)
            && Lifetime.ValueEquals(other.Lifetime)
            && CustomClaimNames.ValueEquals(other.CustomClaimNames)
            && VaultHost.ValueEquals(other.VaultHost)
            && Tls.ValueEquals(other.Tls)
            && Port.ValueEquals(other.Port)
            && AuthenticationPath.ValueEquals(other.AuthenticationPath)
            && Namespace.ValueEquals(other.Namespace)
            && Role.ValueEquals(other.Role)
            && ForwardingConfig.ValueEquals(other.ForwardingConfig)
            && PrivateNetworkAccess.ValueEquals(other.PrivateNetworkAccess);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Issuer);
        hash.AddValue(Subject);
        hash.AddValue(SubjectType);
        hash.AddValue(Lifetime);
        hash.AddValue(CustomClaimNames);
        hash.AddValue(VaultHost);
        hash.AddValue(Tls);
        hash.AddValue(Port);
        hash.AddValue(AuthenticationPath);
        hash.AddValue(Namespace);
        hash.AddValue(Role);
        hash.AddValue(ForwardingConfig);
        hash.AddValue(PrivateNetworkAccess);

        return hash.ToHashCode();
    }
}
