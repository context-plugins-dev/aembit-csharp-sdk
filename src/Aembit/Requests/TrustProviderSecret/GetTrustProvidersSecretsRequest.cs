using System;

namespace Aembit.Requests.TrustProviderSecret;

/// <summary>
/// The inputs of the GetTrustProvidersSecrets operation.
/// </summary>
public sealed record GetTrustProvidersSecretsRequest
{
    /// <summary>
    /// ID of Trust Provider
    /// </summary>
    public required Guid TpId { get; init; }

    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public Guid? XAembitResourceSet { get; init; }
}
