using System.Collections.Generic;
using System.Text.Json.Serialization;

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
    public AuthorizationEventDataMetaDto2? Meta { get; init; }

    /// <summary>
    /// Outcome information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome")]
    public AuthorizationEventOutcomeDto2? Outcome { get; init; }

    /// <summary>
    /// Client Request information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequest")]
    public ClientRequestDto2? ClientRequest { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environment")]
    public AuthorizationEventEnvironmentDataDto? Environment { get; init; }

    /// <summary>
    /// Client Workload information for an individual Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientWorkload")]
    public AuthorizationEventEntityResultDto7? ClientWorkload { get; init; }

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
    public AuthorizationEventEntityResultDto2? ServerWorkload { get; init; }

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
    public AuthorizationEventEntityResultDto4? AccessPolicy { get; init; }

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
    public AuthorizationEventCpResultDto2? CredentialProvider { get; init; }

    /// <summary>
    /// User information of the Aembit Access Authorization Event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public string? User { get; init; }
}
