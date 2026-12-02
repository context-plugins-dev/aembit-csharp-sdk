using System;
using Aembit.Models;

namespace Aembit.Requests.Auth;

/// <summary>
/// The inputs of the EdgeApiAuth operation.
/// </summary>
public sealed record EdgeApiAuthRequest
{
    /// <summary>
    /// The Resource Set ID corresponding to the Trust Provider you want to authenticate with. If not specified, the default Resource Set will be used.
    /// </summary>
    public Guid? XAembitResourceSet { get; init; }

    public AuthRequest? Body { get; init; }
}
