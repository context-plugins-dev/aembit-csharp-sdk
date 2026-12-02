using System;
using Aembit.Models;

namespace Aembit.Requests.CredentialProviderDeprecated;

/// <summary>
/// The inputs of the PutCredentialProvider operation.
/// </summary>
public sealed record PutCredentialProviderRequest
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// CredentialProviderDTO
    /// </summary>
    public CredentialProviderDto? Body { get; init; }
}
