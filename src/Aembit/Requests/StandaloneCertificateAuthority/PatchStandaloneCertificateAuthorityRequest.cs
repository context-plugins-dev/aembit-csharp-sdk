using System;
using Aembit.Models;

namespace Aembit.Requests.StandaloneCertificateAuthority;

/// <summary>
/// The inputs of the PatchStandaloneCertificateAuthority operation.
/// </summary>
public sealed record PatchStandaloneCertificateAuthorityRequest
{
    /// <summary>
    /// ID of Standalone Certificate Authority
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// StandaloneCertificatePatchDTO
    /// </summary>
    public StandaloneCertificatePatchDto? Body { get; init; }
}
