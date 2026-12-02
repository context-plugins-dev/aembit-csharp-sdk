using System;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Response to a request for Public Key Validation
/// </summary>
public record PublicKeyValidationDto
{
    /// <summary>
    /// True if the Public Key was valid, False otherwise
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isValidContent")]
    public bool? IsValidContent { get; init; }

    /// <summary>
    /// Thumbprint of the Public Key
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thumbprint")]
    public string? Thumbprint { get; init; }

    /// <summary>
    /// Expiration of the Public Key Certificate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expirationDate")]
    public DateTimeOffset? ExpirationDate { get; init; }

    /// <summary>
    /// Expiration of the Public Key Certificate in String Format
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expirationDateString")]
    public string? ExpirationDateString { get; init; }

    /// <summary>
    /// Subject of the Public Key Certificate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateSubject")]
    public string? CertificateSubject { get; init; }

    /// <summary>
    /// Serial Number of the Public Key Certificate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serialNumber")]
    public string? SerialNumber { get; init; }

    /// <summary>
    /// Message describing why the Public Key was not valid if IsValidContent is False
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// Certificate or Public Key
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pemType")]
    public string? PemType { get; init; }
}
