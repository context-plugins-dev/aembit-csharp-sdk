using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models;

/// <summary>
/// An individual Aembit Access Authorization Event
/// </summary>
public record AuthorizationEventDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizationChain")]
    public IReadOnlyList<string>? AuthorizationChain { get; init; }

    /// <summary>
    /// Metadata for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public AuthorizationEventDataMetaDtoAuthorizationEventDto? Meta { get; init; }

    /// <summary>
    /// Outcome information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome")]
    public AuthorizationEventOutcomeDtoAuthorizationEventDto? Outcome { get; init; }

    /// <summary>
    /// Client Request information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequest")]
    public ClientRequestDtoAuthorizationEventDto? ClientRequest { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environment")]
    public AuthorizationEventEnvironmentDataDto? Environment { get; init; }

    /// <summary>
    /// Client Workload information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientWorkload")]
    public AuthorizationEventEntityResultDtoAuthorizationEventDtoVariantPswnjv? ClientWorkload { get; init; }

    /// <summary>
    /// Client Workload information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientWorkloads")]
    public IReadOnlyList<AuthorizationEventEntityResultDto>? ClientWorkloads { get; init; }

    /// <summary>
    /// Server Workload information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverWorkload")]
    public AuthorizationEventEntityResultDtoAuthorizationEventDto? ServerWorkload { get; init; }

    /// <summary>
    /// Server Workload information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverWorkloads")]
    public IReadOnlyList<AuthorizationEventEntityResultDto>? ServerWorkloads { get; init; }

    /// <summary>
    /// Access Policy information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessPolicy")]
    public AuthorizationEventEntityResultDtoAuthorizationEventDtoVariantMuzteg? AccessPolicy { get; init; }

    /// <summary>
    /// Access Policy information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessPolicies")]
    public IReadOnlyList<AuthorizationEventEntityResultDto>? AccessPolicies { get; init; }

    /// <summary>
    /// Trust Provider information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustProviders")]
    public IReadOnlyList<AuthorizationEventAtttestationResultDto>? TrustProviders { get; init; }

    /// <summary>
    /// Access Condition information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessConditions")]
    public IReadOnlyList<AuthorizationEventAtttestationResultDto>? AccessConditions { get; init; }

    /// <summary>
    /// Content Security information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentSecurity")]
    public IReadOnlyList<AuthorizationEventAtttestationResultDto>? ContentSecurity { get; init; }

    /// <summary>
    /// Credential Provider information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialProvider")]
    public AuthorizationEventCpResultDtoAuthorizationEventDto? CredentialProvider { get; init; }

    /// <summary>
    /// User information of the Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public string? User { get; init; }

    public virtual bool Equals(AuthorizationEventDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthorizationChain.ValueEquals(other.AuthorizationChain)
            && Meta.ValueEquals(other.Meta)
            && Outcome.ValueEquals(other.Outcome)
            && ClientRequest.ValueEquals(other.ClientRequest)
            && Environment.ValueEquals(other.Environment)
            && ClientWorkload.ValueEquals(other.ClientWorkload)
            && ClientWorkloads.ValueEquals(other.ClientWorkloads)
            && ServerWorkload.ValueEquals(other.ServerWorkload)
            && ServerWorkloads.ValueEquals(other.ServerWorkloads)
            && AccessPolicy.ValueEquals(other.AccessPolicy)
            && AccessPolicies.ValueEquals(other.AccessPolicies)
            && TrustProviders.ValueEquals(other.TrustProviders)
            && AccessConditions.ValueEquals(other.AccessConditions)
            && ContentSecurity.ValueEquals(other.ContentSecurity)
            && CredentialProvider.ValueEquals(other.CredentialProvider)
            && User.ValueEquals(other.User);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuthorizationChain);
        hash.AddValue(Meta);
        hash.AddValue(Outcome);
        hash.AddValue(ClientRequest);
        hash.AddValue(Environment);
        hash.AddValue(ClientWorkload);
        hash.AddValue(ClientWorkloads);
        hash.AddValue(ServerWorkload);
        hash.AddValue(ServerWorkloads);
        hash.AddValue(AccessPolicy);
        hash.AddValue(AccessPolicies);
        hash.AddValue(TrustProviders);
        hash.AddValue(AccessConditions);
        hash.AddValue(ContentSecurity);
        hash.AddValue(CredentialProvider);
        hash.AddValue(User);

        return hash.ToHashCode();
    }
}
