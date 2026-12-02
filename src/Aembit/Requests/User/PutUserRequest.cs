using Aembit.Models;

namespace Aembit.Requests.User;

/// <summary>
/// The inputs of the PutUser operation.
/// </summary>
public sealed record PutUserRequest
{
    public required string Id { get; init; }

    /// <summary>
    /// UserDTO
    /// </summary>
    public UserDto? Body { get; init; }
}
