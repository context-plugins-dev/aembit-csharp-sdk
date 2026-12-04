using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of AccessConditionV2DTO, TimeAccessConditionDTO.
/// </summary>
[JsonConverter(typeof(TimeAccessConditionDtoConverter))]
public record TimeAccessConditionDto
{
    public required AccessConditionV2Dto AccessConditionV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required TimeAccessConditionDtoProperties TimeAccessConditionDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out AccessConditionV2Dto accessConditionV2Dto,
        out TimeAccessConditionDtoProperties timeAccessConditionDtoProperties)
    {
        accessConditionV2Dto = AccessConditionV2Dto;
        timeAccessConditionDtoProperties = TimeAccessConditionDtoProperties;
    }

    public static implicit operator AccessConditionV2Dto(TimeAccessConditionDto value) => value.AccessConditionV2Dto;

    public static implicit operator TimeAccessConditionDtoProperties(TimeAccessConditionDto value) =>
        value.TimeAccessConditionDtoProperties;
}

file class TimeAccessConditionDtoConverter : JsonConverter<TimeAccessConditionDto>
{
    public override TimeAccessConditionDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var accessConditionV2Dto = root.Deserialize<AccessConditionV2Dto>(options) ??
            throw new JsonException("Failed to deserialize AccessConditionV2Dto");
        var timeAccessConditionDtoProperties = root.Deserialize<TimeAccessConditionDtoProperties>(options) ??
            throw new JsonException("Failed to deserialize TimeAccessConditionDtoProperties");
        return new TimeAccessConditionDto
        {
            AccessConditionV2Dto = accessConditionV2Dto,
            TimeAccessConditionDtoProperties = timeAccessConditionDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, TimeAccessConditionDto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.TimeAccessConditionDtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.AccessConditionV2Dto, options), written);
        writer.WriteEndObject();
    }
}
