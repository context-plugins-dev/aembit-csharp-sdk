using System;
using Aembit.Models;

namespace Aembit.Requests.TrustProviderSecret;

/// <summary>
/// The inputs of the PostTrustProviderSecret operation.
/// </summary>
public sealed record PostTrustProviderSecretRequest
{
    /// <summary>
    /// ID of Trust Provider
    /// </summary>
    public required Guid TpId { get; init; }

    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// TrustProviderDTO
    /// </summary>
    public TrustProviderSecretSlimDto? Body { get; init; }
}
