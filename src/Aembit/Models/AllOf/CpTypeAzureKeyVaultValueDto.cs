using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderV2DTO, CPTypeAzureKeyVaultValueDTO.
/// </summary>
[JsonConverter(typeof(CpTypeAzureKeyVaultValueDtoConverter))]
public record CpTypeAzureKeyVaultValueDto
{
    public required CredentialProviderV2Dto CredentialProviderV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CpTypeAzureKeyVaultValueDtoProperties CpTypeAzureKeyVaultValueDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderV2Dto credentialProviderV2Dto,
        out CpTypeAzureKeyVaultValueDtoProperties cpTypeAzureKeyVaultValueDtoProperties)
    {
        credentialProviderV2Dto = CredentialProviderV2Dto;
        cpTypeAzureKeyVaultValueDtoProperties = CpTypeAzureKeyVaultValueDtoProperties;
    }

    public static implicit operator CredentialProviderV2Dto(CpTypeAzureKeyVaultValueDto value) =>
        value.CredentialProviderV2Dto;

    public static implicit operator CpTypeAzureKeyVaultValueDtoProperties(CpTypeAzureKeyVaultValueDto value) =>
        value.CpTypeAzureKeyVaultValueDtoProperties;
}

file class CpTypeAzureKeyVaultValueDtoConverter : JsonConverter<CpTypeAzureKeyVaultValueDto>
{
    public override CpTypeAzureKeyVaultValueDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderV2Dto = root.Deserialize<CredentialProviderV2Dto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderV2Dto");
        var cpTypeAzureKeyVaultValueDtoProperties = root.Deserialize<CpTypeAzureKeyVaultValueDtoProperties>(options) ??
            throw new JsonException("Failed to deserialize CpTypeAzureKeyVaultValueDtoProperties");
        return new CpTypeAzureKeyVaultValueDto
        {
            CredentialProviderV2Dto = credentialProviderV2Dto,
            CpTypeAzureKeyVaultValueDtoProperties = cpTypeAzureKeyVaultValueDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, CpTypeAzureKeyVaultValueDto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CpTypeAzureKeyVaultValueDtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CredentialProviderV2Dto, options), written);
        writer.WriteEndObject();
    }
}
