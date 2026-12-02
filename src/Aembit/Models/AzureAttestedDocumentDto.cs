using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Azure Instance Metadata Service (IMDS) Attested Data document.
/// </summary>
public record AzureAttestedDocumentDto
{
    /// <summary>
    /// The encoding of the IMDS document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encoding")]
    public string? Encoding { get; init; }

    /// <summary>
    /// The Base64-encoded signature (PKCS7 container) returned by the Azure IMDS 'document' field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signature")]
    public string? Signature { get; init; }

    /// <summary>
    /// The cryptographic nonce passed to the IMDS endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nonce")]
    public string? Nonce { get; init; }
}
