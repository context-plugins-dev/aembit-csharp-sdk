using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Azure-specific attestation data for Client Workload identification
/// </summary>
public record AzureAttestationDto
{
    /// <summary>
    /// Azure Instance Metadata Service (IMDS) Attested Data document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attestedDocument")]
    public AzureAttestedDocumentDto? AttestedDocument { get; init; }
}
