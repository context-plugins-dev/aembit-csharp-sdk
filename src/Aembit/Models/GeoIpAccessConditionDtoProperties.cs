using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models;

public record GeoIpAccessConditionDtoProperties
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locations")]
    public IReadOnlyList<GeoIpAccessConditionLocationDto>? Locations { get; init; }

    public virtual bool Equals(GeoIpAccessConditionDtoProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Locations.ValueEquals(other.Locations);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Locations);

        return hash.ToHashCode();
    }
}
