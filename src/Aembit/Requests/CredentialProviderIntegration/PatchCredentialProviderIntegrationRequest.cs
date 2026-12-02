using System;
using Aembit.Models;

namespace Aembit.Requests.CredentialProviderIntegration;

/// <summary>
/// The inputs of the PatchCredentialProviderIntegration operation.
/// </summary>
public sealed record PatchCredentialProviderIntegrationRequest
{
    /// <summary>
    /// ID of Credential Provider Integration
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// CredentialProviderIntegrationPatchDTO
    /// </summary>
    public CredentialProviderIntegrationPatchDto? Body { get; init; }
}
