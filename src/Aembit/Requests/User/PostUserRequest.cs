using Aembit.Models;

namespace Aembit.Requests.User;

/// <summary>
/// The inputs of the PostUser operation.
/// </summary>
public sealed record PostUserRequest
{
    /// <summary>
    /// UserDTO
    /// </summary>
    public UserDto? Body { get; init; }
}
