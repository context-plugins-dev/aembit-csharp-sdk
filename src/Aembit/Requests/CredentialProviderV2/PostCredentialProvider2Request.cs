using System;
using Aembit.Models.AnyOf;

namespace Aembit.Requests.CredentialProviderV2;

/// <summary>
/// The inputs of the PostCredentialProvider2 operation.
/// </summary>
public sealed record PostCredentialProvider2Request
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// CredentialProviderV2DTO
    /// </summary>
    public ApiV2CredentialProvidersRequest? Body { get; init; }
}
