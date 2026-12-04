using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderV2DTO, CPTypeVaultClientTokenV2DTO.
/// </summary>
[JsonConverter(typeof(CpTypeVaultClientTokenV2DtoConverter))]
public record CpTypeVaultClientTokenV2Dto
{
    public required CredentialProviderV2Dto CredentialProviderV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CpTypeVaultClientTokenV2DtoProperties CpTypeVaultClientTokenV2DtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderV2Dto credentialProviderV2Dto,
        out CpTypeVaultClientTokenV2DtoProperties cpTypeVaultClientTokenV2DtoProperties)
    {
        credentialProviderV2Dto = CredentialProviderV2Dto;
        cpTypeVaultClientTokenV2DtoProperties = CpTypeVaultClientTokenV2DtoProperties;
    }

    public static implicit operator CredentialProviderV2Dto(CpTypeVaultClientTokenV2Dto value) =>
        value.CredentialProviderV2Dto;

    public static implicit operator CpTypeVaultClientTokenV2DtoProperties(CpTypeVaultClientTokenV2Dto value) =>
        value.CpTypeVaultClientTokenV2DtoProperties;
}

file class CpTypeVaultClientTokenV2DtoConverter : JsonConverter<CpTypeVaultClientTokenV2Dto>
{
    public override CpTypeVaultClientTokenV2Dto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderV2Dto = root.Deserialize<CredentialProviderV2Dto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderV2Dto");
        var cpTypeVaultClientTokenV2DtoProperties = root.Deserialize<CpTypeVaultClientTokenV2DtoProperties>(options) ??
            throw new JsonException("Failed to deserialize CpTypeVaultClientTokenV2DtoProperties");
        return new CpTypeVaultClientTokenV2Dto
        {
            CredentialProviderV2Dto = credentialProviderV2Dto,
            CpTypeVaultClientTokenV2DtoProperties = cpTypeVaultClientTokenV2DtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, CpTypeVaultClientTokenV2Dto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CpTypeVaultClientTokenV2DtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CredentialProviderV2Dto, options), written);
        writer.WriteEndObject();
    }
}
