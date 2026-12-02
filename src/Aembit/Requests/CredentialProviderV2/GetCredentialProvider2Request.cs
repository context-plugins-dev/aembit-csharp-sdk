using System;

namespace Aembit.Requests.CredentialProviderV2;

/// <summary>
/// The inputs of the GetCredentialProvider2 operation.
/// </summary>
public sealed record GetCredentialProvider2Request
{
    /// <summary>
    /// ID of Credential Provider
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
