using Aembit.Models;

namespace Aembit.Requests.Routing;

/// <summary>
/// The inputs of the PostRouting operation.
/// </summary>
public sealed record PostRoutingRequest
{
    /// <summary>
    /// RoutingDTO
    /// </summary>
    public RoutingDto? Body { get; init; }
}
