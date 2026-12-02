using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Models.Enums;

namespace Aembit.Models;

public record TrustProviderSecretSlimDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public Guid? ExternalId { get; init; }

    [JsonPropertyName("secret")]
    [MinLength(1)]
    public required string Secret { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TrustProviderSecretType? Type { get; init; }
}
