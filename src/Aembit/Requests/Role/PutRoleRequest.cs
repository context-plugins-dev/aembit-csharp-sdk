using Aembit.Models;

namespace Aembit.Requests.Role;

/// <summary>
/// The inputs of the PutRole operation.
/// </summary>
public sealed record PutRoleRequest
{
    /// <summary>
    /// RoleDTO
    /// </summary>
    public RoleDto? Body { get; init; }
}
