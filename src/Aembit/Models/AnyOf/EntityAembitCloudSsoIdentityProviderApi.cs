using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;
using Aembit.Core.Models;
using Aembit.Models.AllOf;

namespace Aembit.Models.AnyOf;

/// <summary>
/// Individual SSO Identity Provider
/// </summary>
[JsonConverter(typeof(EntityAembitCloudSsoIdentityProviderApiConverter))]
public record EntityAembitCloudSsoIdentityProviderApi
{
    private readonly Optional<SsoIdentityProviderDto> _ssoIdentityProviderDtoValue;

    private readonly Optional<SamlIdentityProviderDto> _samlIdentityProviderDtoValue;

    private readonly Optional<OidcIdentityProviderDto> _oidcIdentityProviderDtoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private EntityAembitCloudSsoIdentityProviderApi(Optional<SsoIdentityProviderDto> ssoIdentityProviderDtoValue,
        Optional<SamlIdentityProviderDto> samlIdentityProviderDtoValue,
        Optional<OidcIdentityProviderDto> oidcIdentityProviderDtoValue,
        Optional<UnknownArm> unknownValue)
    {
        _ssoIdentityProviderDtoValue = ssoIdentityProviderDtoValue;
        _samlIdentityProviderDtoValue = samlIdentityProviderDtoValue;
        _oidcIdentityProviderDtoValue = oidcIdentityProviderDtoValue;
        _unknownValue = unknownValue;
    }

    public static EntityAembitCloudSsoIdentityProviderApi SsoIdentityProviderDto(SsoIdentityProviderDto value) =>
        new(Optional<SsoIdentityProviderDto>.Some(value), default, default, default);

    public static EntityAembitCloudSsoIdentityProviderApi SamlIdentityProviderDto(SamlIdentityProviderDto value) =>
        new(default, Optional<SamlIdentityProviderDto>.Some(value), default, default);

    public static EntityAembitCloudSsoIdentityProviderApi OidcIdentityProviderDto(OidcIdentityProviderDto value) =>
        new(default, default, Optional<OidcIdentityProviderDto>.Some(value), default);

    internal static EntityAembitCloudSsoIdentityProviderApi Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetSsoIdentityProviderDto([NotNullWhen(true)] out SsoIdentityProviderDto? value) =>
        _ssoIdentityProviderDtoValue.TryGetValue(out value);

    public bool TryGetSamlIdentityProviderDto([NotNullWhen(true)] out SamlIdentityProviderDto? value) =>
        _samlIdentityProviderDtoValue.TryGetValue(out value);

    public bool TryGetOidcIdentityProviderDto([NotNullWhen(true)] out OidcIdentityProviderDto? value) =>
        _oidcIdentityProviderDtoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator EntityAembitCloudSsoIdentityProviderApi(SsoIdentityProviderDto value) =>
        SsoIdentityProviderDto(value);

    public static implicit operator EntityAembitCloudSsoIdentityProviderApi(SamlIdentityProviderDto value) =>
        SamlIdentityProviderDto(value);

    public static implicit operator EntityAembitCloudSsoIdentityProviderApi(OidcIdentityProviderDto value) =>
        OidcIdentityProviderDto(value);

    public TResult Match<TResult>(Func<SsoIdentityProviderDto, TResult> onSsoIdentityProviderDto,
        Func<SamlIdentityProviderDto, TResult> onSamlIdentityProviderDto,
        Func<OidcIdentityProviderDto, TResult> onOidcIdentityProviderDto,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSsoIdentityProviderDto(out var ssoIdentityProviderDtoValue) => onSsoIdentityProviderDto(
                ssoIdentityProviderDtoValue),
            _ when TryGetSamlIdentityProviderDto(out var samlIdentityProviderDtoValue) => onSamlIdentityProviderDto(
                samlIdentityProviderDtoValue),
            _ when TryGetOidcIdentityProviderDto(out var oidcIdentityProviderDtoValue) => onOidcIdentityProviderDto(
                oidcIdentityProviderDtoValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(EntityAembitCloudSsoIdentityProviderApi)} holds no value.")
        };

    public void Match(Action<SsoIdentityProviderDto> onSsoIdentityProviderDto,
        Action<SamlIdentityProviderDto> onSamlIdentityProviderDto,
        Action<OidcIdentityProviderDto> onOidcIdentityProviderDto,
        Action<JsonElement> otherwise)
    {
        if (TryGetSsoIdentityProviderDto(out var ssoIdentityProviderDtoValue)) onSsoIdentityProviderDto(
            ssoIdentityProviderDtoValue);
        else if (TryGetSamlIdentityProviderDto(out var samlIdentityProviderDtoValue)) onSamlIdentityProviderDto(
            samlIdentityProviderDtoValue);
        else if (TryGetOidcIdentityProviderDto(out var oidcIdentityProviderDtoValue)) onOidcIdentityProviderDto(
            oidcIdentityProviderDtoValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(EntityAembitCloudSsoIdentityProviderApi)} holds no value.");
    }
}

file sealed class EntityAembitCloudSsoIdentityProviderApiConverter : JsonConverter<EntityAembitCloudSsoIdentityProviderApi>
{
    public override EntityAembitCloudSsoIdentityProviderApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<SsoIdentityProviderDto>(root, options, out var ssoIdentityProviderDtoValue))
        {
            return EntityAembitCloudSsoIdentityProviderApi.SsoIdentityProviderDto(ssoIdentityProviderDtoValue);
        }
        if (JsonSerializer.TryDeserialize<SamlIdentityProviderDto>(root, options, out var samlIdentityProviderDtoValue))
        {
            return EntityAembitCloudSsoIdentityProviderApi.SamlIdentityProviderDto(samlIdentityProviderDtoValue);
        }
        if (JsonSerializer.TryDeserialize<OidcIdentityProviderDto>(root, options, out var oidcIdentityProviderDtoValue))
        {
            return EntityAembitCloudSsoIdentityProviderApi.OidcIdentityProviderDto(oidcIdentityProviderDtoValue);
        }
        return EntityAembitCloudSsoIdentityProviderApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        EntityAembitCloudSsoIdentityProviderApi value,
        JsonSerializerOptions options)
    {
        if (value.TryGetSsoIdentityProviderDto(out var ssoIdentityProviderDtoValue))
        {
            JsonSerializer.Serialize(writer, ssoIdentityProviderDtoValue, options);
        }
        else if (value.TryGetSamlIdentityProviderDto(out var samlIdentityProviderDtoValue))
        {
            JsonSerializer.Serialize(writer, samlIdentityProviderDtoValue, options);
        }
        else if (value.TryGetOidcIdentityProviderDto(out var oidcIdentityProviderDtoValue))
        {
            JsonSerializer.Serialize(writer, oidcIdentityProviderDtoValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(EntityAembitCloudSsoIdentityProviderApi)} contains no valid value to serialize.");
        }
    }
}
