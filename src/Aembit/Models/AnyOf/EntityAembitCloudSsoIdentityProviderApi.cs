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
    private readonly Optional<OidcIdentityProviderDto> _oidcIdentityProviderDtoValue;

    private readonly Optional<SsoIdentityProviderDto> _ssoIdentityProviderDtoValue;

    private readonly Optional<SamlIdentityProviderDto> _samlIdentityProviderDtoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private EntityAembitCloudSsoIdentityProviderApi(Optional<OidcIdentityProviderDto> oidcIdentityProviderDtoValue,
        Optional<SsoIdentityProviderDto> ssoIdentityProviderDtoValue,
        Optional<SamlIdentityProviderDto> samlIdentityProviderDtoValue,
        Optional<UnknownArm> unknownValue)
    {
        _oidcIdentityProviderDtoValue = oidcIdentityProviderDtoValue;
        _ssoIdentityProviderDtoValue = ssoIdentityProviderDtoValue;
        _samlIdentityProviderDtoValue = samlIdentityProviderDtoValue;
        _unknownValue = unknownValue;
    }

    public static EntityAembitCloudSsoIdentityProviderApi OidcIdentityProviderDto(OidcIdentityProviderDto value) =>
        new(Optional<OidcIdentityProviderDto>.Some(value), default, default, default);

    public static EntityAembitCloudSsoIdentityProviderApi SsoIdentityProviderDto(SsoIdentityProviderDto value) =>
        new(default, Optional<SsoIdentityProviderDto>.Some(value), default, default);

    public static EntityAembitCloudSsoIdentityProviderApi SamlIdentityProviderDto(SamlIdentityProviderDto value) =>
        new(default, default, Optional<SamlIdentityProviderDto>.Some(value), default);

    internal static EntityAembitCloudSsoIdentityProviderApi Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetOidcIdentityProviderDto([NotNullWhen(true)] out OidcIdentityProviderDto? value) =>
        _oidcIdentityProviderDtoValue.TryGetValue(out value);

    public bool TryGetSsoIdentityProviderDto([NotNullWhen(true)] out SsoIdentityProviderDto? value) =>
        _ssoIdentityProviderDtoValue.TryGetValue(out value);

    public bool TryGetSamlIdentityProviderDto([NotNullWhen(true)] out SamlIdentityProviderDto? value) =>
        _samlIdentityProviderDtoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator EntityAembitCloudSsoIdentityProviderApi(OidcIdentityProviderDto value) =>
        OidcIdentityProviderDto(value);

    public static implicit operator EntityAembitCloudSsoIdentityProviderApi(SsoIdentityProviderDto value) =>
        SsoIdentityProviderDto(value);

    public static implicit operator EntityAembitCloudSsoIdentityProviderApi(SamlIdentityProviderDto value) =>
        SamlIdentityProviderDto(value);

    public TResult Match<TResult>(Func<OidcIdentityProviderDto, TResult> onOidcIdentityProviderDto,
        Func<SsoIdentityProviderDto, TResult> onSsoIdentityProviderDto,
        Func<SamlIdentityProviderDto, TResult> onSamlIdentityProviderDto,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetOidcIdentityProviderDto(out var oidcIdentityProviderDtoValue) => onOidcIdentityProviderDto(
                oidcIdentityProviderDtoValue),
            _ when TryGetSsoIdentityProviderDto(out var ssoIdentityProviderDtoValue) => onSsoIdentityProviderDto(
                ssoIdentityProviderDtoValue),
            _ when TryGetSamlIdentityProviderDto(out var samlIdentityProviderDtoValue) => onSamlIdentityProviderDto(
                samlIdentityProviderDtoValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(EntityAembitCloudSsoIdentityProviderApi)} holds no value.")
        };

    public void Match(Action<OidcIdentityProviderDto> onOidcIdentityProviderDto,
        Action<SsoIdentityProviderDto> onSsoIdentityProviderDto,
        Action<SamlIdentityProviderDto> onSamlIdentityProviderDto,
        Action<JsonElement> otherwise)
    {
        if (TryGetOidcIdentityProviderDto(out var oidcIdentityProviderDtoValue)) onOidcIdentityProviderDto(
            oidcIdentityProviderDtoValue);
        else if (TryGetSsoIdentityProviderDto(out var ssoIdentityProviderDtoValue)) onSsoIdentityProviderDto(
            ssoIdentityProviderDtoValue);
        else if (TryGetSamlIdentityProviderDto(out var samlIdentityProviderDtoValue)) onSamlIdentityProviderDto(
            samlIdentityProviderDtoValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(EntityAembitCloudSsoIdentityProviderApi)} holds no value.");
    }

    public virtual bool Equals(EntityAembitCloudSsoIdentityProviderApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetOidcIdentityProviderDto(out var value) => other.TryGetOidcIdentityProviderDto(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetSsoIdentityProviderDto(out var value) => other.TryGetSsoIdentityProviderDto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetSamlIdentityProviderDto(out var value) => other.TryGetSamlIdentityProviderDto(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetOidcIdentityProviderDto(out var oidcIdentityProviderDtoValue))
        {
            hash.Add(0);
            hash.AddValue(oidcIdentityProviderDtoValue);
        }
        else if (TryGetSsoIdentityProviderDto(out var ssoIdentityProviderDtoValue))
        {
            hash.Add(1);
            hash.AddValue(ssoIdentityProviderDtoValue);
        }
        else if (TryGetSamlIdentityProviderDto(out var samlIdentityProviderDtoValue))
        {
            hash.Add(2);
            hash.AddValue(samlIdentityProviderDtoValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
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
        if (JsonSerializer.TryDeserialize<OidcIdentityProviderDto>(root, options, out var oidcIdentityProviderDtoValue))
        {
            return EntityAembitCloudSsoIdentityProviderApi.OidcIdentityProviderDto(oidcIdentityProviderDtoValue);
        }
        if (JsonSerializer.TryDeserialize<SsoIdentityProviderDto>(root, options, out var ssoIdentityProviderDtoValue))
        {
            return EntityAembitCloudSsoIdentityProviderApi.SsoIdentityProviderDto(ssoIdentityProviderDtoValue);
        }
        if (JsonSerializer.TryDeserialize<SamlIdentityProviderDto>(root, options, out var samlIdentityProviderDtoValue))
        {
            return EntityAembitCloudSsoIdentityProviderApi.SamlIdentityProviderDto(samlIdentityProviderDtoValue);
        }
        return EntityAembitCloudSsoIdentityProviderApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        EntityAembitCloudSsoIdentityProviderApi value,
        JsonSerializerOptions options)
    {
        if (value.TryGetOidcIdentityProviderDto(out var oidcIdentityProviderDtoValue))
        {
            JsonSerializer.Serialize(writer, oidcIdentityProviderDtoValue, options);
        }
        else if (value.TryGetSsoIdentityProviderDto(out var ssoIdentityProviderDtoValue))
        {
            JsonSerializer.Serialize(writer, ssoIdentityProviderDtoValue, options);
        }
        else if (value.TryGetSamlIdentityProviderDto(out var samlIdentityProviderDtoValue))
        {
            JsonSerializer.Serialize(writer, samlIdentityProviderDtoValue, options);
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
