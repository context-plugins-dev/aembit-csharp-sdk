using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of IntegrationV2DTO, CrowdStrikeIntegrationDTO.
/// </summary>
[JsonConverter(typeof(CrowdStrikeIntegrationDtoConverter))]
public record CrowdStrikeIntegrationDto
{
    public required IntegrationV2Dto IntegrationV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CrowdStrikeIntegrationDtoProperties CrowdStrikeIntegrationDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out IntegrationV2Dto integrationV2Dto,
        out CrowdStrikeIntegrationDtoProperties crowdStrikeIntegrationDtoProperties)
    {
        integrationV2Dto = IntegrationV2Dto;
        crowdStrikeIntegrationDtoProperties = CrowdStrikeIntegrationDtoProperties;
    }

    public static implicit operator IntegrationV2Dto(CrowdStrikeIntegrationDto value) => value.IntegrationV2Dto;

    public static implicit operator CrowdStrikeIntegrationDtoProperties(CrowdStrikeIntegrationDto value) =>
        value.CrowdStrikeIntegrationDtoProperties;
}

file class CrowdStrikeIntegrationDtoConverter : JsonConverter<CrowdStrikeIntegrationDto>
{
    public override CrowdStrikeIntegrationDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var integrationV2Dto = root.Deserialize<IntegrationV2Dto>(options) ??
            throw new JsonException("Failed to deserialize IntegrationV2Dto");
        var crowdStrikeIntegrationDtoProperties = root.Deserialize<CrowdStrikeIntegrationDtoProperties>(options) ??
            throw new JsonException("Failed to deserialize CrowdStrikeIntegrationDtoProperties");
        return new CrowdStrikeIntegrationDto
        {
            IntegrationV2Dto = integrationV2Dto,
            CrowdStrikeIntegrationDtoProperties = crowdStrikeIntegrationDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, CrowdStrikeIntegrationDto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CrowdStrikeIntegrationDtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.IntegrationV2Dto, options), written);
        writer.WriteEndObject();
    }
}
