using Aembit.Models;

namespace Aembit.Requests.Routing;

/// <summary>
/// The inputs of the PutRouting operation.
/// </summary>
public sealed record PutRoutingRequest
{
    /// <summary>
    /// RoutingDTO
    /// </summary>
    public RoutingDto? Body { get; init; }
}
