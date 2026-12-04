using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderV2DTO, CPTypeOAuth2AuthorizationCodeUIV2DTO.
/// </summary>
[JsonConverter(typeof(CpTypeOAuth2AuthorizationCodeUiv2DtoConverter))]
public record CpTypeOAuth2AuthorizationCodeUiv2Dto
{
    public required CredentialProviderV2Dto CredentialProviderV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CpTypeOAuth2AuthorizationCodeUiv2DtoProperties CpTypeOAuth2AuthorizationCodeUiv2DtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderV2Dto credentialProviderV2Dto,
        out CpTypeOAuth2AuthorizationCodeUiv2DtoProperties cpTypeOAuth2AuthorizationCodeUiv2DtoProperties)
    {
        credentialProviderV2Dto = CredentialProviderV2Dto;
        cpTypeOAuth2AuthorizationCodeUiv2DtoProperties = CpTypeOAuth2AuthorizationCodeUiv2DtoProperties;
    }

    public static implicit operator CredentialProviderV2Dto(CpTypeOAuth2AuthorizationCodeUiv2Dto value) =>
        value.CredentialProviderV2Dto;

    public static implicit operator CpTypeOAuth2AuthorizationCodeUiv2DtoProperties(CpTypeOAuth2AuthorizationCodeUiv2Dto value) =>
        value.CpTypeOAuth2AuthorizationCodeUiv2DtoProperties;
}

file class CpTypeOAuth2AuthorizationCodeUiv2DtoConverter : JsonConverter<CpTypeOAuth2AuthorizationCodeUiv2Dto>
{
    public override CpTypeOAuth2AuthorizationCodeUiv2Dto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderV2Dto = root.Deserialize<CredentialProviderV2Dto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderV2Dto");
        var cpTypeOAuth2AuthorizationCodeUiv2DtoProperties = root.Deserialize<CpTypeOAuth2AuthorizationCodeUiv2DtoProperties>(
            options) ??
            throw new JsonException("Failed to deserialize CpTypeOAuth2AuthorizationCodeUiv2DtoProperties");
        return new CpTypeOAuth2AuthorizationCodeUiv2Dto
        {
            CredentialProviderV2Dto = credentialProviderV2Dto,
            CpTypeOAuth2AuthorizationCodeUiv2DtoProperties = cpTypeOAuth2AuthorizationCodeUiv2DtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer,
        CpTypeOAuth2AuthorizationCodeUiv2Dto value,
        JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CpTypeOAuth2AuthorizationCodeUiv2DtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CredentialProviderV2Dto, options), written);
        writer.WriteEndObject();
    }
}
