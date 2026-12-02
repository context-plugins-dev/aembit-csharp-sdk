using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record CpTypeUsernamePasswordUiv2DtoProperties
{
    /// <summary>
    /// Username
    /// </summary>
    [JsonPropertyName("username")]
    [MinLength(1)]
    public required string Username { get; init; }

    /// <summary>
    /// Password. Set to null on updates if not wish to change it
    /// </summary>
    [JsonPropertyName("password")]
    [MinLength(1)]
    public required string Password { get; init; }
}
