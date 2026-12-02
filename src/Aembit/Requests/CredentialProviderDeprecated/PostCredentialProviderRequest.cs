using System;
using Aembit.Models;

namespace Aembit.Requests.CredentialProviderDeprecated;

/// <summary>
/// The inputs of the PostCredentialProvider operation.
/// </summary>
public sealed record PostCredentialProviderRequest
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// CredentialProviderDTO
    /// </summary>
    public CredentialProviderDto? Body { get; init; }
}
