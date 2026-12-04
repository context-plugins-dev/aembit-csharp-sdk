using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderV2DTO, CPTypeAzureEntraFederationV2DTO.
/// </summary>
[JsonConverter(typeof(CpTypeAzureEntraFederationV2DtoConverter))]
public record CpTypeAzureEntraFederationV2Dto
{
    public required CredentialProviderV2Dto CredentialProviderV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CpTypeAzureEntraFederationV2DtoProperties CpTypeAzureEntraFederationV2DtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderV2Dto credentialProviderV2Dto,
        out CpTypeAzureEntraFederationV2DtoProperties cpTypeAzureEntraFederationV2DtoProperties)
    {
        credentialProviderV2Dto = CredentialProviderV2Dto;
        cpTypeAzureEntraFederationV2DtoProperties = CpTypeAzureEntraFederationV2DtoProperties;
    }

    public static implicit operator CredentialProviderV2Dto(CpTypeAzureEntraFederationV2Dto value) =>
        value.CredentialProviderV2Dto;

    public static implicit operator CpTypeAzureEntraFederationV2DtoProperties(CpTypeAzureEntraFederationV2Dto value) =>
        value.CpTypeAzureEntraFederationV2DtoProperties;
}

file class CpTypeAzureEntraFederationV2DtoConverter : JsonConverter<CpTypeAzureEntraFederationV2Dto>
{
    public override CpTypeAzureEntraFederationV2Dto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderV2Dto = root.Deserialize<CredentialProviderV2Dto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderV2Dto");
        var cpTypeAzureEntraFederationV2DtoProperties = root.Deserialize<CpTypeAzureEntraFederationV2DtoProperties>(
            options) ??
            throw new JsonException("Failed to deserialize CpTypeAzureEntraFederationV2DtoProperties");
        return new CpTypeAzureEntraFederationV2Dto
        {
            CredentialProviderV2Dto = credentialProviderV2Dto,
            CpTypeAzureEntraFederationV2DtoProperties = cpTypeAzureEntraFederationV2DtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer,
        CpTypeAzureEntraFederationV2Dto value,
        JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CpTypeAzureEntraFederationV2DtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CredentialProviderV2Dto, options), written);
        writer.WriteEndObject();
    }
}
