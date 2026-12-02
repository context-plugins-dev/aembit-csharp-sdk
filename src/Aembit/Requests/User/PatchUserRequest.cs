using System;
using Aembit.Models;

namespace Aembit.Requests.User;

/// <summary>
/// The inputs of the PatchUser operation.
/// </summary>
public sealed record PatchUserRequest
{
    /// <summary>
    /// ID of User
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// UserPatchDTO
    /// </summary>
    public UserPatchDto? Body { get; init; }
}
