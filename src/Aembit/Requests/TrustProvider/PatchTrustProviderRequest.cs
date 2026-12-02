using System;
using Aembit.Models;

namespace Aembit.Requests.TrustProvider;

/// <summary>
/// The inputs of the PatchTrustProvider operation.
/// </summary>
public sealed record PatchTrustProviderRequest
{
    /// <summary>
    /// ID of Trust Provider
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// TrustProviderPatchDTO
    /// </summary>
    public TrustProviderPatchDto? Body { get; init; }
}
