using System;

namespace Aembit.Requests.StandaloneCertificateAuthority;

/// <summary>
/// The inputs of the DeleteStandaloneCertificateAuthority operation.
/// </summary>
public sealed record DeleteStandaloneCertificateAuthorityRequest
{
    /// <summary>
    /// ID of Standalone Certificate Authority
    /// </summary>
    public required Guid Id { get; init; }
}
