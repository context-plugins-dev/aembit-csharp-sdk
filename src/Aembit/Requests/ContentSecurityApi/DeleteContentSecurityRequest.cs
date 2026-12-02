using System;

namespace Aembit.Requests.ContentSecurityApi;

/// <summary>
/// The inputs of the DeleteContentSecurity operation.
/// </summary>
public sealed record DeleteContentSecurityRequest
{
    /// <summary>
    /// ID of Content Security
    /// </summary>
    public required Guid Id { get; init; }
}
