using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderV2DTO, CPTypeApiKeyUIV2DTO.
/// </summary>
[JsonConverter(typeof(CpTypeApiKeyUiv2DtoConverter))]
public record CpTypeApiKeyUiv2Dto
{
    public required CredentialProviderV2Dto CredentialProviderV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CpTypeApiKeyUiv2DtoProperties CpTypeApiKeyUiv2DtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderV2Dto credentialProviderV2Dto,
        out CpTypeApiKeyUiv2DtoProperties cpTypeApiKeyUiv2DtoProperties)
    {
        credentialProviderV2Dto = CredentialProviderV2Dto;
        cpTypeApiKeyUiv2DtoProperties = CpTypeApiKeyUiv2DtoProperties;
    }

    public static implicit operator CredentialProviderV2Dto(CpTypeApiKeyUiv2Dto value) => value.CredentialProviderV2Dto;

    public static implicit operator CpTypeApiKeyUiv2DtoProperties(CpTypeApiKeyUiv2Dto value) =>
        value.CpTypeApiKeyUiv2DtoProperties;
}

file class CpTypeApiKeyUiv2DtoConverter : JsonConverter<CpTypeApiKeyUiv2Dto>
{
    public override CpTypeApiKeyUiv2Dto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderV2Dto = root.Deserialize<CredentialProviderV2Dto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderV2Dto");
        var cpTypeApiKeyUiv2DtoProperties = root.Deserialize<CpTypeApiKeyUiv2DtoProperties>(options) ??
            throw new JsonException("Failed to deserialize CpTypeApiKeyUiv2DtoProperties");
        return new CpTypeApiKeyUiv2Dto
        {
            CredentialProviderV2Dto = credentialProviderV2Dto,
            CpTypeApiKeyUiv2DtoProperties = cpTypeApiKeyUiv2DtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, CpTypeApiKeyUiv2Dto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CpTypeApiKeyUiv2DtoProperties, options), written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CredentialProviderV2Dto, options), written);
        writer.WriteEndObject();
    }
}
