using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record GeoIpAccessConditionDtoProperties
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locations")]
    public IReadOnlyList<GeoIpAccessConditionLocationDto>? Locations { get; init; }
}
