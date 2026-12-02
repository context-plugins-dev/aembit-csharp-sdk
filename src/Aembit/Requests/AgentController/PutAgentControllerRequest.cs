using Aembit.Models;

namespace Aembit.Requests.AgentController;

/// <summary>
/// The inputs of the PutAgentController operation.
/// </summary>
public sealed record PutAgentControllerRequest
{
    /// <summary>
    /// AgentControllerDTO
    /// </summary>
    public AgentControllerDto? Body { get; init; }
}
