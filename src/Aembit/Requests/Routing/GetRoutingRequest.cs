using System;

namespace Aembit.Requests.Routing;

/// <summary>
/// The inputs of the GetRouting operation.
/// </summary>
public sealed record GetRoutingRequest
{
    /// <summary>
    /// ID of Routing
    /// </summary>
    public required Guid Id { get; init; }
}
