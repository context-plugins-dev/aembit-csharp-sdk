using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderV2DTO, CPTypeAembitAccessTokenV2DTO.
/// </summary>
[JsonConverter(typeof(CpTypeAembitAccessTokenV2DtoConverter))]
public record CpTypeAembitAccessTokenV2Dto
{
    public required CredentialProviderV2Dto CredentialProviderV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CpTypeAembitAccessTokenV2DtoProperties CpTypeAembitAccessTokenV2DtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderV2Dto credentialProviderV2Dto,
        out CpTypeAembitAccessTokenV2DtoProperties cpTypeAembitAccessTokenV2DtoProperties)
    {
        credentialProviderV2Dto = CredentialProviderV2Dto;
        cpTypeAembitAccessTokenV2DtoProperties = CpTypeAembitAccessTokenV2DtoProperties;
    }

    public static implicit operator CredentialProviderV2Dto(CpTypeAembitAccessTokenV2Dto value) =>
        value.CredentialProviderV2Dto;

    public static implicit operator CpTypeAembitAccessTokenV2DtoProperties(CpTypeAembitAccessTokenV2Dto value) =>
        value.CpTypeAembitAccessTokenV2DtoProperties;
}

file class CpTypeAembitAccessTokenV2DtoConverter : JsonConverter<CpTypeAembitAccessTokenV2Dto>
{
    public override CpTypeAembitAccessTokenV2Dto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderV2Dto = root.Deserialize<CredentialProviderV2Dto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderV2Dto");
        var cpTypeAembitAccessTokenV2DtoProperties = root.Deserialize<CpTypeAembitAccessTokenV2DtoProperties>(
            options) ??
            throw new JsonException("Failed to deserialize CpTypeAembitAccessTokenV2DtoProperties");
        return new CpTypeAembitAccessTokenV2Dto
        {
            CredentialProviderV2Dto = credentialProviderV2Dto,
            CpTypeAembitAccessTokenV2DtoProperties = cpTypeAembitAccessTokenV2DtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, CpTypeAembitAccessTokenV2Dto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CpTypeAembitAccessTokenV2DtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CredentialProviderV2Dto, options), written);
        writer.WriteEndObject();
    }
}
