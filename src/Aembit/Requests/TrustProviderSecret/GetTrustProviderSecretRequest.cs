using System;

namespace Aembit.Requests.TrustProviderSecret;

/// <summary>
/// The inputs of the GetTrustProviderSecret operation.
/// </summary>
public sealed record GetTrustProviderSecretRequest
{
    /// <summary>
    /// ID of Trust Provider
    /// </summary>
    public required Guid TpId { get; init; }

    /// <summary>
    /// ID of Trust Provider Secret
    /// </summary>
    public required Guid SecretId { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
