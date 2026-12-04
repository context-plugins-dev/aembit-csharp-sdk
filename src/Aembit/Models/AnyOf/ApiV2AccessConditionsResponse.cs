using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;
using Aembit.Core.Models;
using Aembit.Models.AllOf;

namespace Aembit.Models.AnyOf;

[JsonConverter(typeof(ApiV2AccessConditionsResponseConverter))]
public record ApiV2AccessConditionsResponse
{
    private readonly Optional<AccessConditionV2Dto> _accessConditionV2DtoValue;

    private readonly Optional<CrowdStrikeAccessConditionDto> _crowdStrikeAccessConditionDtoValue;

    private readonly Optional<WizAccessConditionDto> _wizAccessConditionDtoValue;

    private readonly Optional<GeoIpAccessConditionDto> _geoIpAccessConditionDtoValue;

    private readonly Optional<TimeAccessConditionDto> _timeAccessConditionDtoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV2AccessConditionsResponse(Optional<AccessConditionV2Dto> accessConditionV2DtoValue,
        Optional<CrowdStrikeAccessConditionDto> crowdStrikeAccessConditionDtoValue,
        Optional<WizAccessConditionDto> wizAccessConditionDtoValue,
        Optional<GeoIpAccessConditionDto> geoIpAccessConditionDtoValue,
        Optional<TimeAccessConditionDto> timeAccessConditionDtoValue,
        Optional<UnknownArm> unknownValue)
    {
        _accessConditionV2DtoValue = accessConditionV2DtoValue;
        _crowdStrikeAccessConditionDtoValue = crowdStrikeAccessConditionDtoValue;
        _wizAccessConditionDtoValue = wizAccessConditionDtoValue;
        _geoIpAccessConditionDtoValue = geoIpAccessConditionDtoValue;
        _timeAccessConditionDtoValue = timeAccessConditionDtoValue;
        _unknownValue = unknownValue;
    }

    public static ApiV2AccessConditionsResponse AccessConditionV2Dto(AccessConditionV2Dto value) =>
        new(Optional<AccessConditionV2Dto>.Some(value), default, default, default, default, default);

    public static ApiV2AccessConditionsResponse CrowdStrikeAccessConditionDto(CrowdStrikeAccessConditionDto value) =>
        new(default, Optional<CrowdStrikeAccessConditionDto>.Some(value), default, default, default, default);

    public static ApiV2AccessConditionsResponse WizAccessConditionDto(WizAccessConditionDto value) =>
        new(default, default, Optional<WizAccessConditionDto>.Some(value), default, default, default);

    public static ApiV2AccessConditionsResponse GeoIpAccessConditionDto(GeoIpAccessConditionDto value) =>
        new(default, default, default, Optional<GeoIpAccessConditionDto>.Some(value), default, default);

    public static ApiV2AccessConditionsResponse TimeAccessConditionDto(TimeAccessConditionDto value) =>
        new(default, default, default, default, Optional<TimeAccessConditionDto>.Some(value), default);

    internal static ApiV2AccessConditionsResponse Unknown(JsonElement value) =>
        new(default, default, default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetAccessConditionV2Dto([NotNullWhen(true)] out AccessConditionV2Dto? value) =>
        _accessConditionV2DtoValue.TryGetValue(out value);

    public bool TryGetCrowdStrikeAccessConditionDto([NotNullWhen(true)] out CrowdStrikeAccessConditionDto? value) =>
        _crowdStrikeAccessConditionDtoValue.TryGetValue(out value);

    public bool TryGetWizAccessConditionDto([NotNullWhen(true)] out WizAccessConditionDto? value) =>
        _wizAccessConditionDtoValue.TryGetValue(out value);

    public bool TryGetGeoIpAccessConditionDto([NotNullWhen(true)] out GeoIpAccessConditionDto? value) =>
        _geoIpAccessConditionDtoValue.TryGetValue(out value);

    public bool TryGetTimeAccessConditionDto([NotNullWhen(true)] out TimeAccessConditionDto? value) =>
        _timeAccessConditionDtoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV2AccessConditionsResponse(AccessConditionV2Dto value) =>
        AccessConditionV2Dto(value);

    public static implicit operator ApiV2AccessConditionsResponse(CrowdStrikeAccessConditionDto value) =>
        CrowdStrikeAccessConditionDto(value);

    public static implicit operator ApiV2AccessConditionsResponse(WizAccessConditionDto value) =>
        WizAccessConditionDto(value);

    public static implicit operator ApiV2AccessConditionsResponse(GeoIpAccessConditionDto value) =>
        GeoIpAccessConditionDto(value);

    public static implicit operator ApiV2AccessConditionsResponse(TimeAccessConditionDto value) =>
        TimeAccessConditionDto(value);

    public TResult Match<TResult>(Func<AccessConditionV2Dto, TResult> onAccessConditionV2Dto,
        Func<CrowdStrikeAccessConditionDto, TResult> onCrowdStrikeAccessConditionDto,
        Func<WizAccessConditionDto, TResult> onWizAccessConditionDto,
        Func<GeoIpAccessConditionDto, TResult> onGeoIpAccessConditionDto,
        Func<TimeAccessConditionDto, TResult> onTimeAccessConditionDto,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessConditionV2Dto(out var accessConditionV2DtoValue) => onAccessConditionV2Dto(
                accessConditionV2DtoValue),
            _ when TryGetCrowdStrikeAccessConditionDto(
                out var crowdStrikeAccessConditionDtoValue) => onCrowdStrikeAccessConditionDto(
                crowdStrikeAccessConditionDtoValue),
            _ when TryGetWizAccessConditionDto(out var wizAccessConditionDtoValue) => onWizAccessConditionDto(
                wizAccessConditionDtoValue),
            _ when TryGetGeoIpAccessConditionDto(out var geoIpAccessConditionDtoValue) => onGeoIpAccessConditionDto(
                geoIpAccessConditionDtoValue),
            _ when TryGetTimeAccessConditionDto(out var timeAccessConditionDtoValue) => onTimeAccessConditionDto(
                timeAccessConditionDtoValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV2AccessConditionsResponse)} holds no value.")
        };

    public void Match(Action<AccessConditionV2Dto> onAccessConditionV2Dto,
        Action<CrowdStrikeAccessConditionDto> onCrowdStrikeAccessConditionDto,
        Action<WizAccessConditionDto> onWizAccessConditionDto,
        Action<GeoIpAccessConditionDto> onGeoIpAccessConditionDto,
        Action<TimeAccessConditionDto> onTimeAccessConditionDto,
        Action<JsonElement> otherwise)
    {
        if (TryGetAccessConditionV2Dto(out var accessConditionV2DtoValue)) onAccessConditionV2Dto(
            accessConditionV2DtoValue);
        else if (TryGetCrowdStrikeAccessConditionDto(
            out var crowdStrikeAccessConditionDtoValue)) onCrowdStrikeAccessConditionDto(
            crowdStrikeAccessConditionDtoValue);
        else if (TryGetWizAccessConditionDto(out var wizAccessConditionDtoValue)) onWizAccessConditionDto(
            wizAccessConditionDtoValue);
        else if (TryGetGeoIpAccessConditionDto(out var geoIpAccessConditionDtoValue)) onGeoIpAccessConditionDto(
            geoIpAccessConditionDtoValue);
        else if (TryGetTimeAccessConditionDto(out var timeAccessConditionDtoValue)) onTimeAccessConditionDto(
            timeAccessConditionDtoValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV2AccessConditionsResponse)} holds no value.");
    }

    public virtual bool Equals(ApiV2AccessConditionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetAccessConditionV2Dto(out var value) => other.TryGetAccessConditionV2Dto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCrowdStrikeAccessConditionDto(out var value) => other.TryGetCrowdStrikeAccessConditionDto(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWizAccessConditionDto(out var value) => other.TryGetWizAccessConditionDto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGeoIpAccessConditionDto(out var value) => other.TryGetGeoIpAccessConditionDto(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetTimeAccessConditionDto(out var value) => other.TryGetTimeAccessConditionDto(out var otherValue)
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

        if (TryGetAccessConditionV2Dto(out var accessConditionV2DtoValue))
        {
            hash.Add(0);
            hash.AddValue(accessConditionV2DtoValue);
        }
        else if (TryGetCrowdStrikeAccessConditionDto(out var crowdStrikeAccessConditionDtoValue))
        {
            hash.Add(1);
            hash.AddValue(crowdStrikeAccessConditionDtoValue);
        }
        else if (TryGetWizAccessConditionDto(out var wizAccessConditionDtoValue))
        {
            hash.Add(2);
            hash.AddValue(wizAccessConditionDtoValue);
        }
        else if (TryGetGeoIpAccessConditionDto(out var geoIpAccessConditionDtoValue))
        {
            hash.Add(3);
            hash.AddValue(geoIpAccessConditionDtoValue);
        }
        else if (TryGetTimeAccessConditionDto(out var timeAccessConditionDtoValue))
        {
            hash.Add(4);
            hash.AddValue(timeAccessConditionDtoValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(5);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ApiV2AccessConditionsResponseConverter : JsonConverter<ApiV2AccessConditionsResponse>
{
    public override ApiV2AccessConditionsResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<AccessConditionV2Dto>(root, options, out var accessConditionV2DtoValue))
        {
            return ApiV2AccessConditionsResponse.AccessConditionV2Dto(accessConditionV2DtoValue);
        }
        if (JsonSerializer.TryDeserialize<CrowdStrikeAccessConditionDto>(
            root,
            options,
            out var crowdStrikeAccessConditionDtoValue))
        {
            return ApiV2AccessConditionsResponse.CrowdStrikeAccessConditionDto(crowdStrikeAccessConditionDtoValue);
        }
        if (JsonSerializer.TryDeserialize<WizAccessConditionDto>(root, options, out var wizAccessConditionDtoValue))
        {
            return ApiV2AccessConditionsResponse.WizAccessConditionDto(wizAccessConditionDtoValue);
        }
        if (JsonSerializer.TryDeserialize<GeoIpAccessConditionDto>(root, options, out var geoIpAccessConditionDtoValue))
        {
            return ApiV2AccessConditionsResponse.GeoIpAccessConditionDto(geoIpAccessConditionDtoValue);
        }
        if (JsonSerializer.TryDeserialize<TimeAccessConditionDto>(root, options, out var timeAccessConditionDtoValue))
        {
            return ApiV2AccessConditionsResponse.TimeAccessConditionDto(timeAccessConditionDtoValue);
        }
        return ApiV2AccessConditionsResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ApiV2AccessConditionsResponse value,
        JsonSerializerOptions options)
    {
        if (value.TryGetAccessConditionV2Dto(out var accessConditionV2DtoValue))
        {
            JsonSerializer.Serialize(writer, accessConditionV2DtoValue, options);
        }
        else if (value.TryGetCrowdStrikeAccessConditionDto(out var crowdStrikeAccessConditionDtoValue))
        {
            JsonSerializer.Serialize(writer, crowdStrikeAccessConditionDtoValue, options);
        }
        else if (value.TryGetWizAccessConditionDto(out var wizAccessConditionDtoValue))
        {
            JsonSerializer.Serialize(writer, wizAccessConditionDtoValue, options);
        }
        else if (value.TryGetGeoIpAccessConditionDto(out var geoIpAccessConditionDtoValue))
        {
            JsonSerializer.Serialize(writer, geoIpAccessConditionDtoValue, options);
        }
        else if (value.TryGetTimeAccessConditionDto(out var timeAccessConditionDtoValue))
        {
            JsonSerializer.Serialize(writer, timeAccessConditionDtoValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ApiV2AccessConditionsResponse)} contains no valid value to serialize.");
        }
    }
}
