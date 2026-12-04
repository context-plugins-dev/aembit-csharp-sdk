using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of AccessConditionV2DTO, WizAccessConditionDTO.
/// </summary>
[JsonConverter(typeof(WizAccessConditionDtoConverter))]
public record WizAccessConditionDto
{
    public required AccessConditionV2Dto AccessConditionV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required WizAccessConditionDtoProperties WizAccessConditionDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out AccessConditionV2Dto accessConditionV2Dto,
        out WizAccessConditionDtoProperties wizAccessConditionDtoProperties)
    {
        accessConditionV2Dto = AccessConditionV2Dto;
        wizAccessConditionDtoProperties = WizAccessConditionDtoProperties;
    }

    public static implicit operator AccessConditionV2Dto(WizAccessConditionDto value) => value.AccessConditionV2Dto;

    public static implicit operator WizAccessConditionDtoProperties(WizAccessConditionDto value) =>
        value.WizAccessConditionDtoProperties;
}

file class WizAccessConditionDtoConverter : JsonConverter<WizAccessConditionDto>
{
    public override WizAccessConditionDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var accessConditionV2Dto = root.Deserialize<AccessConditionV2Dto>(options) ??
            throw new JsonException("Failed to deserialize AccessConditionV2Dto");
        var wizAccessConditionDtoProperties = root.Deserialize<WizAccessConditionDtoProperties>(options) ??
            throw new JsonException("Failed to deserialize WizAccessConditionDtoProperties");
        return new WizAccessConditionDto
        {
            AccessConditionV2Dto = accessConditionV2Dto,
            WizAccessConditionDtoProperties = wizAccessConditionDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, WizAccessConditionDto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.WizAccessConditionDtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.AccessConditionV2Dto, options), written);
        writer.WriteEndObject();
    }
}
