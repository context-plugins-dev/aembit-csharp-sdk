using System;

namespace Aembit.Requests.AccessAuthorizationEvent;

/// <summary>
/// The inputs of the GetAccessAuthorizationEvent operation.
/// </summary>
public sealed record GetAccessAuthorizationEventRequest
{
    /// <summary>
    /// ID of Access Authorization Event
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
