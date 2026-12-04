using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of ContentSecurityDTO, CrowdStrikeAIDRContentSecurityDTO.
/// </summary>
[JsonConverter(typeof(CrowdStrikeAidrContentSecurityDtoConverter))]
public record CrowdStrikeAidrContentSecurityDto
{
    public required ContentSecurityDto ContentSecurityDto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CrowdStrikeAidrContentSecurityDtoProperties CrowdStrikeAidrContentSecurityDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out ContentSecurityDto contentSecurityDto,
        out CrowdStrikeAidrContentSecurityDtoProperties crowdStrikeAidrContentSecurityDtoProperties)
    {
        contentSecurityDto = ContentSecurityDto;
        crowdStrikeAidrContentSecurityDtoProperties = CrowdStrikeAidrContentSecurityDtoProperties;
    }

    public static implicit operator ContentSecurityDto(CrowdStrikeAidrContentSecurityDto value) =>
        value.ContentSecurityDto;

    public static implicit operator CrowdStrikeAidrContentSecurityDtoProperties(CrowdStrikeAidrContentSecurityDto value) =>
        value.CrowdStrikeAidrContentSecurityDtoProperties;
}

file class CrowdStrikeAidrContentSecurityDtoConverter : JsonConverter<CrowdStrikeAidrContentSecurityDto>
{
    public override CrowdStrikeAidrContentSecurityDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var contentSecurityDto = root.Deserialize<ContentSecurityDto>(options) ??
            throw new JsonException("Failed to deserialize ContentSecurityDto");
        var crowdStrikeAidrContentSecurityDtoProperties = root.Deserialize<CrowdStrikeAidrContentSecurityDtoProperties>(
            options) ??
            throw new JsonException("Failed to deserialize CrowdStrikeAidrContentSecurityDtoProperties");
        return new CrowdStrikeAidrContentSecurityDto
        {
            ContentSecurityDto = contentSecurityDto,
            CrowdStrikeAidrContentSecurityDtoProperties = crowdStrikeAidrContentSecurityDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer,
        CrowdStrikeAidrContentSecurityDto value,
        JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CrowdStrikeAidrContentSecurityDtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.ContentSecurityDto, options), written);
        writer.WriteEndObject();
    }
}
