using Aembit.Models;

namespace Aembit.Requests.AgentController;

/// <summary>
/// The inputs of the PostAgentController operation.
/// </summary>
public sealed record PostAgentControllerRequest
{
    /// <summary>
    /// AgentControllerDTO
    /// </summary>
    public AgentControllerDto? Body { get; init; }
}
