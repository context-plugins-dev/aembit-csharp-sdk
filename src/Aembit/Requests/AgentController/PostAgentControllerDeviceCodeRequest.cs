using System;

namespace Aembit.Requests.AgentController;

/// <summary>
/// The inputs of the PostAgentControllerDeviceCode operation.
/// </summary>
public sealed record PostAgentControllerDeviceCodeRequest
{
    /// <summary>
    /// ID of Agent Controller
    /// </summary>
    public required Guid AgentControllerExternalId { get; init; }
}
