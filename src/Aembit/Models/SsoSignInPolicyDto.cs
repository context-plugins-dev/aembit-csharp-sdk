using System.Text.Json.Serialization;

namespace Aembit.Models;

public record SsoSignInPolicyDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ssoRequired")]
    public bool? SsoRequired { get; init; }
}
