using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderV2DTO, CPTypeOpenAiWifV2DTO.
/// </summary>
[JsonConverter(typeof(CpTypeOpenAiWifV2DtoConverter))]
public record CpTypeOpenAiWifV2Dto
{
    public required CredentialProviderV2Dto CredentialProviderV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CpTypeOpenAiWifV2DtoProperties CpTypeOpenAiWifV2DtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderV2Dto credentialProviderV2Dto,
        out CpTypeOpenAiWifV2DtoProperties cpTypeOpenAiWifV2DtoProperties)
    {
        credentialProviderV2Dto = CredentialProviderV2Dto;
        cpTypeOpenAiWifV2DtoProperties = CpTypeOpenAiWifV2DtoProperties;
    }

    public static implicit operator CredentialProviderV2Dto(CpTypeOpenAiWifV2Dto value) =>
        value.CredentialProviderV2Dto;

    public static implicit operator CpTypeOpenAiWifV2DtoProperties(CpTypeOpenAiWifV2Dto value) =>
        value.CpTypeOpenAiWifV2DtoProperties;
}

file class CpTypeOpenAiWifV2DtoConverter : JsonConverter<CpTypeOpenAiWifV2Dto>
{
    public override CpTypeOpenAiWifV2Dto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderV2Dto = root.Deserialize<CredentialProviderV2Dto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderV2Dto");
        var cpTypeOpenAiWifV2DtoProperties = root.Deserialize<CpTypeOpenAiWifV2DtoProperties>(options) ??
            throw new JsonException("Failed to deserialize CpTypeOpenAiWifV2DtoProperties");
        return new CpTypeOpenAiWifV2Dto
        {
            CredentialProviderV2Dto = credentialProviderV2Dto,
            CpTypeOpenAiWifV2DtoProperties = cpTypeOpenAiWifV2DtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, CpTypeOpenAiWifV2Dto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CpTypeOpenAiWifV2DtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CredentialProviderV2Dto, options), written);
        writer.WriteEndObject();
    }
}
