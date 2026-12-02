using System;

namespace Aembit.Requests.User;

/// <summary>
/// The inputs of the GetUser operation.
/// </summary>
public sealed record GetUserRequest
{
    /// <summary>
    /// ID of User
    /// </summary>
    public required Guid Id { get; init; }
}
