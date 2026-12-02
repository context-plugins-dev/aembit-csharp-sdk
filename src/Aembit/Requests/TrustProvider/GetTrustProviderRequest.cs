using System;

namespace Aembit.Requests.TrustProvider;

/// <summary>
/// The inputs of the GetTrustProvider operation.
/// </summary>
public sealed record GetTrustProviderRequest
{
    /// <summary>
    /// ID of Trust Provider
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
