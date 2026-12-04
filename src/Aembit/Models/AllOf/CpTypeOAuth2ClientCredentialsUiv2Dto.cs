using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderV2DTO, CPTypeOAuth2ClientCredentialsUIV2DTO.
/// </summary>
[JsonConverter(typeof(CpTypeOAuth2ClientCredentialsUiv2DtoConverter))]
public record CpTypeOAuth2ClientCredentialsUiv2Dto
{
    public required CredentialProviderV2Dto CredentialProviderV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CpTypeOAuth2ClientCredentialsUiv2DtoProperties CpTypeOAuth2ClientCredentialsUiv2DtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderV2Dto credentialProviderV2Dto,
        out CpTypeOAuth2ClientCredentialsUiv2DtoProperties cpTypeOAuth2ClientCredentialsUiv2DtoProperties)
    {
        credentialProviderV2Dto = CredentialProviderV2Dto;
        cpTypeOAuth2ClientCredentialsUiv2DtoProperties = CpTypeOAuth2ClientCredentialsUiv2DtoProperties;
    }

    public static implicit operator CredentialProviderV2Dto(CpTypeOAuth2ClientCredentialsUiv2Dto value) =>
        value.CredentialProviderV2Dto;

    public static implicit operator CpTypeOAuth2ClientCredentialsUiv2DtoProperties(CpTypeOAuth2ClientCredentialsUiv2Dto value) =>
        value.CpTypeOAuth2ClientCredentialsUiv2DtoProperties;
}

file class CpTypeOAuth2ClientCredentialsUiv2DtoConverter : JsonConverter<CpTypeOAuth2ClientCredentialsUiv2Dto>
{
    public override CpTypeOAuth2ClientCredentialsUiv2Dto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderV2Dto = root.Deserialize<CredentialProviderV2Dto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderV2Dto");
        var cpTypeOAuth2ClientCredentialsUiv2DtoProperties = root.Deserialize<CpTypeOAuth2ClientCredentialsUiv2DtoProperties>(
            options) ??
            throw new JsonException("Failed to deserialize CpTypeOAuth2ClientCredentialsUiv2DtoProperties");
        return new CpTypeOAuth2ClientCredentialsUiv2Dto
        {
            CredentialProviderV2Dto = credentialProviderV2Dto,
            CpTypeOAuth2ClientCredentialsUiv2DtoProperties = cpTypeOAuth2ClientCredentialsUiv2DtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer,
        CpTypeOAuth2ClientCredentialsUiv2Dto value,
        JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CpTypeOAuth2ClientCredentialsUiv2DtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CredentialProviderV2Dto, options), written);
        writer.WriteEndObject();
    }
}
