using System;

namespace Aembit.Requests.Role;

/// <summary>
/// The inputs of the DeleteRole operation.
/// </summary>
public sealed record DeleteRoleRequest
{
    /// <summary>
    /// ID of Role
    /// </summary>
    public required Guid Id { get; init; }
}
