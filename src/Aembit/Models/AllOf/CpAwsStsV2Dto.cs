using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderV2DTO, CPAwsStsV2DTO.
/// </summary>
[JsonConverter(typeof(CpAwsStsV2DtoConverter))]
public record CpAwsStsV2Dto
{
    public required CredentialProviderV2Dto CredentialProviderV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CpAwsStsV2DtoProperties CpAwsStsV2DtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderV2Dto credentialProviderV2Dto,
        out CpAwsStsV2DtoProperties cpAwsStsV2DtoProperties)
    {
        credentialProviderV2Dto = CredentialProviderV2Dto;
        cpAwsStsV2DtoProperties = CpAwsStsV2DtoProperties;
    }

    public static implicit operator CredentialProviderV2Dto(CpAwsStsV2Dto value) => value.CredentialProviderV2Dto;

    public static implicit operator CpAwsStsV2DtoProperties(CpAwsStsV2Dto value) => value.CpAwsStsV2DtoProperties;
}

file class CpAwsStsV2DtoConverter : JsonConverter<CpAwsStsV2Dto>
{
    public override CpAwsStsV2Dto Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderV2Dto = root.Deserialize<CredentialProviderV2Dto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderV2Dto");
        var cpAwsStsV2DtoProperties = root.Deserialize<CpAwsStsV2DtoProperties>(options) ??
            throw new JsonException("Failed to deserialize CpAwsStsV2DtoProperties");
        return new CpAwsStsV2Dto
        {
            CredentialProviderV2Dto = credentialProviderV2Dto,
            CpAwsStsV2DtoProperties = cpAwsStsV2DtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, CpAwsStsV2Dto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CpAwsStsV2DtoProperties, options), written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CredentialProviderV2Dto, options), written);
        writer.WriteEndObject();
    }
}
