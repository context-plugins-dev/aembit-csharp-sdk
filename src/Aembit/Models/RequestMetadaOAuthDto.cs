using System.Text.Json.Serialization;

namespace Aembit.Models;

public record RequestMetadaOAuthDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redirectUri")]
    public string? RedirectUri { get; init; }
}
