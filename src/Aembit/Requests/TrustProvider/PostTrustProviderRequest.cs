using System;
using Aembit.Models;

namespace Aembit.Requests.TrustProvider;

/// <summary>
/// The inputs of the PostTrustProvider operation.
/// </summary>
public sealed record PostTrustProviderRequest
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// TrustProviderDTO
    /// </summary>
    public TrustProviderDto? Body { get; init; }
}
