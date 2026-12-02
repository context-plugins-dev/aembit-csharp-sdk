using System;
using Aembit.Models;

namespace Aembit.Requests.CredentialProviderDeprecated;

/// <summary>
/// The inputs of the PatchCredentialProvider operation.
/// </summary>
public sealed record PatchCredentialProviderRequest
{
    /// <summary>
    /// ID of Credential Provider
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// CredentialProviderPatchDTO
    /// </summary>
    public CredentialProviderPatchDto? Body { get; init; }
}
