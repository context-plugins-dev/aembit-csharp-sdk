using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderV2DTO, CPTypeUsernamePasswordUIV2DTO.
/// </summary>
[JsonConverter(typeof(CpTypeUsernamePasswordUiv2DtoConverter))]
public record CpTypeUsernamePasswordUiv2Dto
{
    public required CredentialProviderV2Dto CredentialProviderV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CpTypeUsernamePasswordUiv2DtoProperties CpTypeUsernamePasswordUiv2DtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderV2Dto credentialProviderV2Dto,
        out CpTypeUsernamePasswordUiv2DtoProperties cpTypeUsernamePasswordUiv2DtoProperties)
    {
        credentialProviderV2Dto = CredentialProviderV2Dto;
        cpTypeUsernamePasswordUiv2DtoProperties = CpTypeUsernamePasswordUiv2DtoProperties;
    }

    public static implicit operator CredentialProviderV2Dto(CpTypeUsernamePasswordUiv2Dto value) =>
        value.CredentialProviderV2Dto;

    public static implicit operator CpTypeUsernamePasswordUiv2DtoProperties(CpTypeUsernamePasswordUiv2Dto value) =>
        value.CpTypeUsernamePasswordUiv2DtoProperties;
}

file class CpTypeUsernamePasswordUiv2DtoConverter : JsonConverter<CpTypeUsernamePasswordUiv2Dto>
{
    public override CpTypeUsernamePasswordUiv2Dto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderV2Dto = root.Deserialize<CredentialProviderV2Dto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderV2Dto");
        var cpTypeUsernamePasswordUiv2DtoProperties = root.Deserialize<CpTypeUsernamePasswordUiv2DtoProperties>(
            options) ??
            throw new JsonException("Failed to deserialize CpTypeUsernamePasswordUiv2DtoProperties");
        return new CpTypeUsernamePasswordUiv2Dto
        {
            CredentialProviderV2Dto = credentialProviderV2Dto,
            CpTypeUsernamePasswordUiv2DtoProperties = cpTypeUsernamePasswordUiv2DtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer,
        CpTypeUsernamePasswordUiv2Dto value,
        JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CpTypeUsernamePasswordUiv2DtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CredentialProviderV2Dto, options), written);
        writer.WriteEndObject();
    }
}
