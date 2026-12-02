using System.Text.Json.Serialization;

namespace Aembit.Models;

public record RequestMetadaAzureDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vmId")]
    public string? VmId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscriptionId")]
    public string? SubscriptionId { get; init; }
}
