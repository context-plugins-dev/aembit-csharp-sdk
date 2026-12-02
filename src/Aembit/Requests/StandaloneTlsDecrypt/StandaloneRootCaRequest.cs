using System;

namespace Aembit.Requests.StandaloneTlsDecrypt;

/// <summary>
/// The inputs of the StandaloneRootCa operation.
/// </summary>
public sealed record StandaloneRootCaRequest
{
    /// <summary>
    /// ID of Standalone Certificate Authority
    /// </summary>
    public required Guid Id { get; init; }
}
