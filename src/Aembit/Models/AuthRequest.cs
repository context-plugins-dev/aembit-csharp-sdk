using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Identity and attestation information for Client Workload authentication.
/// This request initiates a session with the Aembit Edge API by providing proof of
/// workload identity via a configured Trust Provider.
/// </summary>
public record AuthRequest
{
    /// <summary>
    /// The Aembit ARN of the Trust Provider configured to attest this workload.
    /// Format: 'aembit:{stack}:{tenant}:identity:{type}:{uuid}'
    /// Where to find it:
    /// In the Aembit Admin UI, navigate to 'Trust Providers', select your provider,
    /// and copy the value from the 'ID' field.
    /// </summary>
    [JsonPropertyName("clientId")]
    [MinLength(1)]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Client Workload identifiers for authentication
    /// </summary>
    [JsonPropertyName("client")]
    public required ClientWorkloadDetailsAuthRequest Client
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
