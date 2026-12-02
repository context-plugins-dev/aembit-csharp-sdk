using System;
using Aembit.Models;

namespace Aembit.Requests.Routing;

/// <summary>
/// The inputs of the PatchRouting operation.
/// </summary>
public sealed record PatchRoutingRequest
{
    /// <summary>
    /// ID of Routing
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// RoutingPatchDTO
    /// </summary>
    public RoutingPatchDto? Body { get; init; }
}
