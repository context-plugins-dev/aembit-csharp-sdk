using Aembit.Models;

namespace Aembit.Requests.Role;

/// <summary>
/// The inputs of the PostRole operation.
/// </summary>
public sealed record PostRoleRequest
{
    /// <summary>
    /// RoleDTO
    /// </summary>
    public RoleDto? Body { get; init; }
}
