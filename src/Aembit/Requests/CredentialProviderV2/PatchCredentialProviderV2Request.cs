using System;
using Aembit.Models;

namespace Aembit.Requests.CredentialProviderV2;

/// <summary>
/// The inputs of the PatchCredentialProviderV2 operation.
/// </summary>
public sealed record PatchCredentialProviderV2Request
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
