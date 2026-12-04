using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderV2DTO, CPTypeJWTTokenV2DTO.
/// </summary>
[JsonConverter(typeof(CpTypeJwtTokenV2DtoConverter))]
public record CpTypeJwtTokenV2Dto
{
    public required CredentialProviderV2Dto CredentialProviderV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CpTypeJwtTokenV2DtoProperties CpTypeJwtTokenV2DtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderV2Dto credentialProviderV2Dto,
        out CpTypeJwtTokenV2DtoProperties cpTypeJwtTokenV2DtoProperties)
    {
        credentialProviderV2Dto = CredentialProviderV2Dto;
        cpTypeJwtTokenV2DtoProperties = CpTypeJwtTokenV2DtoProperties;
    }

    public static implicit operator CredentialProviderV2Dto(CpTypeJwtTokenV2Dto value) => value.CredentialProviderV2Dto;

    public static implicit operator CpTypeJwtTokenV2DtoProperties(CpTypeJwtTokenV2Dto value) =>
        value.CpTypeJwtTokenV2DtoProperties;
}

file class CpTypeJwtTokenV2DtoConverter : JsonConverter<CpTypeJwtTokenV2Dto>
{
    public override CpTypeJwtTokenV2Dto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderV2Dto = root.Deserialize<CredentialProviderV2Dto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderV2Dto");
        var cpTypeJwtTokenV2DtoProperties = root.Deserialize<CpTypeJwtTokenV2DtoProperties>(options) ??
            throw new JsonException("Failed to deserialize CpTypeJwtTokenV2DtoProperties");
        return new CpTypeJwtTokenV2Dto
        {
            CredentialProviderV2Dto = credentialProviderV2Dto,
            CpTypeJwtTokenV2DtoProperties = cpTypeJwtTokenV2DtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, CpTypeJwtTokenV2Dto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CpTypeJwtTokenV2DtoProperties, options), written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CredentialProviderV2Dto, options), written);
        writer.WriteEndObject();
    }
}
