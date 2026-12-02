using System;

namespace Aembit.Requests.User;

/// <summary>
/// The inputs of the PostUserUnlock operation.
/// </summary>
public sealed record PostUserUnlockRequest
{
    /// <summary>
    /// ID of User
    /// </summary>
    public required Guid Id { get; init; }
}
