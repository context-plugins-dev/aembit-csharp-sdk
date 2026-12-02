using System;
using Aembit.Models;

namespace Aembit.Requests.Role;

/// <summary>
/// The inputs of the PatchRole operation.
/// </summary>
public sealed record PatchRoleRequest
{
    /// <summary>
    /// ID of Role
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// RolePatchDTO
    /// </summary>
    public RolePatchDto? Body { get; init; }
}
