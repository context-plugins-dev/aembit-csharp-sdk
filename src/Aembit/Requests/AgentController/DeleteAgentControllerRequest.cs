using System;

namespace Aembit.Requests.AgentController;

/// <summary>
/// The inputs of the DeleteAgentController operation.
/// </summary>
public sealed record DeleteAgentControllerRequest
{
    /// <summary>
    /// ID of Agent Controller
    /// </summary>
    public required Guid Id { get; init; }
}
