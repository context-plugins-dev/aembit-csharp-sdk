using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models;

public record TimeAccessConditionDtoProperties
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public IReadOnlyList<TimeAccessConditionScheduleDto>? Schedule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public TimeAccessConditionTimezoneDto? Timezone { get; init; }

    public virtual bool Equals(TimeAccessConditionDtoProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Schedule.ValueEquals(other.Schedule)
            && Timezone.ValueEquals(other.Timezone);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Schedule);
        hash.AddValue(Timezone);

        return hash.ToHashCode();
    }
}
