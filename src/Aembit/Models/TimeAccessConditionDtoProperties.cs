using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Aembit.Models;

public record TimeAccessConditionDtoProperties
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public IReadOnlyList<TimeAccessConditionScheduleDto>? Schedule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public TimeAccessConditionTimezoneDto? Timezone { get; init; }
}
