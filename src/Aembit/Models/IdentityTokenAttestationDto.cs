using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// JWT-based identity token attestation for CI/CD platforms
/// </summary>
public record IdentityTokenAttestationDto
{
    /// <summary>
    /// Identity token for workload attestation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identityToken")]
    public string? IdentityToken { get; init; }
}
