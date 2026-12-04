using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of AccessConditionV2DTO, CrowdStrikeAccessConditionDTO.
/// </summary>
[JsonConverter(typeof(CrowdStrikeAccessConditionDtoConverter))]
public record CrowdStrikeAccessConditionDto
{
    public required AccessConditionV2Dto AccessConditionV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CrowdStrikeAccessConditionDtoProperties CrowdStrikeAccessConditionDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out AccessConditionV2Dto accessConditionV2Dto,
        out CrowdStrikeAccessConditionDtoProperties crowdStrikeAccessConditionDtoProperties)
    {
        accessConditionV2Dto = AccessConditionV2Dto;
        crowdStrikeAccessConditionDtoProperties = CrowdStrikeAccessConditionDtoProperties;
    }

    public static implicit operator AccessConditionV2Dto(CrowdStrikeAccessConditionDto value) =>
        value.AccessConditionV2Dto;

    public static implicit operator CrowdStrikeAccessConditionDtoProperties(CrowdStrikeAccessConditionDto value) =>
        value.CrowdStrikeAccessConditionDtoProperties;
}

file class CrowdStrikeAccessConditionDtoConverter : JsonConverter<CrowdStrikeAccessConditionDto>
{
    public override CrowdStrikeAccessConditionDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var accessConditionV2Dto = root.Deserialize<AccessConditionV2Dto>(options) ??
            throw new JsonException("Failed to deserialize AccessConditionV2Dto");
        var crowdStrikeAccessConditionDtoProperties = root.Deserialize<CrowdStrikeAccessConditionDtoProperties>(
            options) ??
            throw new JsonException("Failed to deserialize CrowdStrikeAccessConditionDtoProperties");
        return new CrowdStrikeAccessConditionDto
        {
            AccessConditionV2Dto = accessConditionV2Dto,
            CrowdStrikeAccessConditionDtoProperties = crowdStrikeAccessConditionDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer,
        CrowdStrikeAccessConditionDto value,
        JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CrowdStrikeAccessConditionDtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.AccessConditionV2Dto, options), written);
        writer.WriteEndObject();
    }
}
