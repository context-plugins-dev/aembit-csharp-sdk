using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of AccessConditionV2DTO, GeoIPAccessConditionDTO.
/// </summary>
[JsonConverter(typeof(GeoIpAccessConditionDtoConverter))]
public record GeoIpAccessConditionDto
{
    public required AccessConditionV2Dto AccessConditionV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required GeoIpAccessConditionDtoProperties GeoIpAccessConditionDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out AccessConditionV2Dto accessConditionV2Dto,
        out GeoIpAccessConditionDtoProperties geoIpAccessConditionDtoProperties)
    {
        accessConditionV2Dto = AccessConditionV2Dto;
        geoIpAccessConditionDtoProperties = GeoIpAccessConditionDtoProperties;
    }

    public static implicit operator AccessConditionV2Dto(GeoIpAccessConditionDto value) => value.AccessConditionV2Dto;

    public static implicit operator GeoIpAccessConditionDtoProperties(GeoIpAccessConditionDto value) =>
        value.GeoIpAccessConditionDtoProperties;
}

file class GeoIpAccessConditionDtoConverter : JsonConverter<GeoIpAccessConditionDto>
{
    public override GeoIpAccessConditionDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var accessConditionV2Dto = root.Deserialize<AccessConditionV2Dto>(options) ??
            throw new JsonException("Failed to deserialize AccessConditionV2Dto");
        var geoIpAccessConditionDtoProperties = root.Deserialize<GeoIpAccessConditionDtoProperties>(options) ??
            throw new JsonException("Failed to deserialize GeoIpAccessConditionDtoProperties");
        return new GeoIpAccessConditionDto
        {
            AccessConditionV2Dto = accessConditionV2Dto,
            GeoIpAccessConditionDtoProperties = geoIpAccessConditionDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, GeoIpAccessConditionDto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.GeoIpAccessConditionDtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.AccessConditionV2Dto, options), written);
        writer.WriteEndObject();
    }
}
