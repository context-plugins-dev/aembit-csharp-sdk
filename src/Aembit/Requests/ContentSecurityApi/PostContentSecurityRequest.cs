using Aembit.Models.AnyOf;

namespace Aembit.Requests.ContentSecurityApi;

/// <summary>
/// The inputs of the PostContentSecurity operation.
/// </summary>
public sealed record PostContentSecurityRequest
{
    /// <summary>
    /// ContentSecurityDTO
    /// </summary>
    public ApiV1ContentSecurityRequest? Body { get; init; }
}
