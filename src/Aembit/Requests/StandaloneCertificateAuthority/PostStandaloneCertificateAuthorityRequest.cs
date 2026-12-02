using Aembit.Models;

namespace Aembit.Requests.StandaloneCertificateAuthority;

/// <summary>
/// The inputs of the PostStandaloneCertificateAuthority operation.
/// </summary>
public sealed record PostStandaloneCertificateAuthorityRequest
{
    /// <summary>
    /// StandaloneCertificateDTO
    /// </summary>
    public StandaloneCertificateRequestDto? Body { get; init; }
}
