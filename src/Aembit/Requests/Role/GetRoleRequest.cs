using System;

namespace Aembit.Requests.Role;

/// <summary>
/// The inputs of the GetRole operation.
/// </summary>
public sealed record GetRoleRequest
{
    /// <summary>
    /// ID of Role
    /// </summary>
    public required Guid Id { get; init; }
}
