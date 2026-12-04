using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of IntegrationV2DTO, WizIntegrationDTO.
/// </summary>
[JsonConverter(typeof(WizIntegrationDtoConverter))]
public record WizIntegrationDto
{
    public required IntegrationV2Dto IntegrationV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required WizIntegrationDtoProperties WizIntegrationDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out IntegrationV2Dto integrationV2Dto,
        out WizIntegrationDtoProperties wizIntegrationDtoProperties)
    {
        integrationV2Dto = IntegrationV2Dto;
        wizIntegrationDtoProperties = WizIntegrationDtoProperties;
    }

    public static implicit operator IntegrationV2Dto(WizIntegrationDto value) => value.IntegrationV2Dto;

    public static implicit operator WizIntegrationDtoProperties(WizIntegrationDto value) =>
        value.WizIntegrationDtoProperties;
}

file class WizIntegrationDtoConverter : JsonConverter<WizIntegrationDto>
{
    public override WizIntegrationDto Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var integrationV2Dto = root.Deserialize<IntegrationV2Dto>(options) ??
            throw new JsonException("Failed to deserialize IntegrationV2Dto");
        var wizIntegrationDtoProperties = root.Deserialize<WizIntegrationDtoProperties>(options) ??
            throw new JsonException("Failed to deserialize WizIntegrationDtoProperties");
        return new WizIntegrationDto
        {
            IntegrationV2Dto = integrationV2Dto,
            WizIntegrationDtoProperties = wizIntegrationDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, WizIntegrationDto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.WizIntegrationDtoProperties, options), written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.IntegrationV2Dto, options), written);
        writer.WriteEndObject();
    }
}
