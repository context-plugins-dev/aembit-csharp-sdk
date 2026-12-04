using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of SSOIdentityProviderDTO, SamlIdentityProviderDTO.
/// </summary>
[JsonConverter(typeof(SamlIdentityProviderDtoConverter))]
public record SamlIdentityProviderDto
{
    public required SsoIdentityProviderDto SsoIdentityProviderDto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required SamlIdentityProviderDtoProperties SamlIdentityProviderDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out SsoIdentityProviderDto ssoIdentityProviderDto,
        out SamlIdentityProviderDtoProperties samlIdentityProviderDtoProperties)
    {
        ssoIdentityProviderDto = SsoIdentityProviderDto;
        samlIdentityProviderDtoProperties = SamlIdentityProviderDtoProperties;
    }

    public static implicit operator SsoIdentityProviderDto(SamlIdentityProviderDto value) =>
        value.SsoIdentityProviderDto;

    public static implicit operator SamlIdentityProviderDtoProperties(SamlIdentityProviderDto value) =>
        value.SamlIdentityProviderDtoProperties;
}

file class SamlIdentityProviderDtoConverter : JsonConverter<SamlIdentityProviderDto>
{
    public override SamlIdentityProviderDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var ssoIdentityProviderDto = root.Deserialize<SsoIdentityProviderDto>(options) ??
            throw new JsonException("Failed to deserialize SsoIdentityProviderDto");
        var samlIdentityProviderDtoProperties = root.Deserialize<SamlIdentityProviderDtoProperties>(options) ??
            throw new JsonException("Failed to deserialize SamlIdentityProviderDtoProperties");
        return new SamlIdentityProviderDto
        {
            SsoIdentityProviderDto = ssoIdentityProviderDto,
            SamlIdentityProviderDtoProperties = samlIdentityProviderDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, SamlIdentityProviderDto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.SamlIdentityProviderDtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.SsoIdentityProviderDto, options), written);
        writer.WriteEndObject();
    }
}
