using System;

namespace Aembit.Requests.User;

/// <summary>
/// The inputs of the DeleteUser operation.
/// </summary>
public sealed record DeleteUserRequest
{
    /// <summary>
    /// ID of User
    /// </summary>
    public required Guid Id { get; init; }
}
