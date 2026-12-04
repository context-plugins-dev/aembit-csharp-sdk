using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderV2DTO, CPTypeClaudeWifV2DTO.
/// </summary>
[JsonConverter(typeof(CpTypeClaudeWifV2DtoConverter))]
public record CpTypeClaudeWifV2Dto
{
    public required CredentialProviderV2Dto CredentialProviderV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CpTypeClaudeWifV2DtoProperties CpTypeClaudeWifV2DtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderV2Dto credentialProviderV2Dto,
        out CpTypeClaudeWifV2DtoProperties cpTypeClaudeWifV2DtoProperties)
    {
        credentialProviderV2Dto = CredentialProviderV2Dto;
        cpTypeClaudeWifV2DtoProperties = CpTypeClaudeWifV2DtoProperties;
    }

    public static implicit operator CredentialProviderV2Dto(CpTypeClaudeWifV2Dto value) =>
        value.CredentialProviderV2Dto;

    public static implicit operator CpTypeClaudeWifV2DtoProperties(CpTypeClaudeWifV2Dto value) =>
        value.CpTypeClaudeWifV2DtoProperties;
}

file class CpTypeClaudeWifV2DtoConverter : JsonConverter<CpTypeClaudeWifV2Dto>
{
    public override CpTypeClaudeWifV2Dto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderV2Dto = root.Deserialize<CredentialProviderV2Dto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderV2Dto");
        var cpTypeClaudeWifV2DtoProperties = root.Deserialize<CpTypeClaudeWifV2DtoProperties>(options) ??
            throw new JsonException("Failed to deserialize CpTypeClaudeWifV2DtoProperties");
        return new CpTypeClaudeWifV2Dto
        {
            CredentialProviderV2Dto = credentialProviderV2Dto,
            CpTypeClaudeWifV2DtoProperties = cpTypeClaudeWifV2DtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, CpTypeClaudeWifV2Dto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CpTypeClaudeWifV2DtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CredentialProviderV2Dto, options), written);
        writer.WriteEndObject();
    }
}
