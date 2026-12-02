using System.Text.Json.Serialization;

namespace Aembit.Models;

public record MfaSignInPolicyDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mfaRequired")]
    public bool? MfaRequired { get; init; }
}
