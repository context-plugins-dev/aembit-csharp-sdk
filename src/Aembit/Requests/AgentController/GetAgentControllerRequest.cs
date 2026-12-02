using System;

namespace Aembit.Requests.AgentController;

/// <summary>
/// The inputs of the GetAgentController operation.
/// </summary>
public sealed record GetAgentControllerRequest
{
    /// <summary>
    /// ID of Agent Controller
    /// </summary>
    public required Guid Id { get; init; }
}
