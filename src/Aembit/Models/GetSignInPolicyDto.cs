using System.Text.Json.Serialization;

namespace Aembit.Models;

public record GetSignInPolicyDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ssoRequired")]
    public bool? SsoRequired { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mfaRequired")]
    public bool? MfaRequired { get; init; }
}
