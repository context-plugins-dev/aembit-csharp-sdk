using System;
using Aembit.Models;

namespace Aembit.Requests.TrustProvider;

/// <summary>
/// The inputs of the PutTrustProvider operation.
/// </summary>
public sealed record PutTrustProviderRequest
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// TrustProviderDTO
    /// </summary>
    public TrustProviderDto? Body { get; init; }
}
