using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models;

public record GeoIpAccessConditionLocationDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    [JsonPropertyName("shortName")]
    [MinLength(1)]
    public required string ShortName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alpha2Code")]
    public string? Alpha2Code { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subdivisions")]
    public IReadOnlyList<GeoIpAccessConditionSubdivisionDto>? Subdivisions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoIPAccessConditionId")]
    public int? GeoIpAccessConditionId { get; init; }

    public virtual bool Equals(GeoIpAccessConditionLocationDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ShortName.ValueEquals(other.ShortName)
            && Alpha2Code.ValueEquals(other.Alpha2Code)
            && Subdivisions.ValueEquals(other.Subdivisions)
            && GeoIpAccessConditionId.ValueEquals(other.GeoIpAccessConditionId);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ShortName);
        hash.AddValue(Alpha2Code);
        hash.AddValue(Subdivisions);
        hash.AddValue(GeoIpAccessConditionId);

        return hash.ToHashCode();
    }
}
