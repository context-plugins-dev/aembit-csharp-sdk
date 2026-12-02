using System;
using Aembit.Models;

namespace Aembit.Requests.AgentController;

/// <summary>
/// The inputs of the PatchAgentController operation.
/// </summary>
public sealed record PatchAgentControllerRequest
{
    /// <summary>
    /// ID of Agent Controller
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// AgentControllerPatchDTO
    /// </summary>
    public AgentControllerPatchDto? Body { get; init; }
}
