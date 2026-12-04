using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderV2DTO, CPTypeGoogleWorkflowIDFederationV2DTO.
/// </summary>
[JsonConverter(typeof(CpTypeGoogleWorkflowIdFederationV2DtoConverter))]
public record CpTypeGoogleWorkflowIdFederationV2Dto
{
    public required CredentialProviderV2Dto CredentialProviderV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CpTypeGoogleWorkflowIdFederationV2DtoProperties CpTypeGoogleWorkflowIdFederationV2DtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderV2Dto credentialProviderV2Dto,
        out CpTypeGoogleWorkflowIdFederationV2DtoProperties cpTypeGoogleWorkflowIdFederationV2DtoProperties)
    {
        credentialProviderV2Dto = CredentialProviderV2Dto;
        cpTypeGoogleWorkflowIdFederationV2DtoProperties = CpTypeGoogleWorkflowIdFederationV2DtoProperties;
    }

    public static implicit operator CredentialProviderV2Dto(CpTypeGoogleWorkflowIdFederationV2Dto value) =>
        value.CredentialProviderV2Dto;

    public static implicit operator CpTypeGoogleWorkflowIdFederationV2DtoProperties(CpTypeGoogleWorkflowIdFederationV2Dto value) =>
        value.CpTypeGoogleWorkflowIdFederationV2DtoProperties;
}

file class CpTypeGoogleWorkflowIdFederationV2DtoConverter : JsonConverter<CpTypeGoogleWorkflowIdFederationV2Dto>
{
    public override CpTypeGoogleWorkflowIdFederationV2Dto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderV2Dto = root.Deserialize<CredentialProviderV2Dto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderV2Dto");
        var cpTypeGoogleWorkflowIdFederationV2DtoProperties = root.Deserialize<CpTypeGoogleWorkflowIdFederationV2DtoProperties>(
            options) ??
            throw new JsonException("Failed to deserialize CpTypeGoogleWorkflowIdFederationV2DtoProperties");
        return new CpTypeGoogleWorkflowIdFederationV2Dto
        {
            CredentialProviderV2Dto = credentialProviderV2Dto,
            CpTypeGoogleWorkflowIdFederationV2DtoProperties = cpTypeGoogleWorkflowIdFederationV2DtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer,
        CpTypeGoogleWorkflowIdFederationV2Dto value,
        JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CpTypeGoogleWorkflowIdFederationV2DtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CredentialProviderV2Dto, options), written);
        writer.WriteEndObject();
    }
}
