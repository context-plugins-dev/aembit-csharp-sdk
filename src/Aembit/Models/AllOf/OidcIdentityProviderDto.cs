using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of SSOIdentityProviderDTO, OidcIdentityProviderDTO.
/// </summary>
[JsonConverter(typeof(OidcIdentityProviderDtoConverter))]
public record OidcIdentityProviderDto
{
    public required SsoIdentityProviderDto SsoIdentityProviderDto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required OidcIdentityProviderDtoProperties OidcIdentityProviderDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out SsoIdentityProviderDto ssoIdentityProviderDto,
        out OidcIdentityProviderDtoProperties oidcIdentityProviderDtoProperties)
    {
        ssoIdentityProviderDto = SsoIdentityProviderDto;
        oidcIdentityProviderDtoProperties = OidcIdentityProviderDtoProperties;
    }

    public static implicit operator SsoIdentityProviderDto(OidcIdentityProviderDto value) =>
        value.SsoIdentityProviderDto;

    public static implicit operator OidcIdentityProviderDtoProperties(OidcIdentityProviderDto value) =>
        value.OidcIdentityProviderDtoProperties;
}

file class OidcIdentityProviderDtoConverter : JsonConverter<OidcIdentityProviderDto>
{
    public override OidcIdentityProviderDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var ssoIdentityProviderDto = root.Deserialize<SsoIdentityProviderDto>(options) ??
            throw new JsonException("Failed to deserialize SsoIdentityProviderDto");
        var oidcIdentityProviderDtoProperties = root.Deserialize<OidcIdentityProviderDtoProperties>(options) ??
            throw new JsonException("Failed to deserialize OidcIdentityProviderDtoProperties");
        return new OidcIdentityProviderDto
        {
            SsoIdentityProviderDto = ssoIdentityProviderDto,
            OidcIdentityProviderDtoProperties = oidcIdentityProviderDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, OidcIdentityProviderDto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.OidcIdentityProviderDtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.SsoIdentityProviderDto, options), written);
        writer.WriteEndObject();
    }
}
