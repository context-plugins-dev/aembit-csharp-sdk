using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;
using Aembit.Core.Models;
using Aembit.Models.AllOf;

namespace Aembit.Models.AnyOf;

/// <summary>
/// Integration Entity used by this Access Condition
/// </summary>
[JsonConverter(typeof(IntegrationConverter))]
public record Integration
{
    private readonly Optional<IntegrationV2Dto> _integrationV2DtoValue;

    private readonly Optional<CrowdStrikeIntegrationDto> _crowdStrikeIntegrationDtoValue;

    private readonly Optional<WizIntegrationDto> _wizIntegrationDtoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Integration(Optional<IntegrationV2Dto> integrationV2DtoValue,
        Optional<CrowdStrikeIntegrationDto> crowdStrikeIntegrationDtoValue,
        Optional<WizIntegrationDto> wizIntegrationDtoValue,
        Optional<UnknownArm> unknownValue)
    {
        _integrationV2DtoValue = integrationV2DtoValue;
        _crowdStrikeIntegrationDtoValue = crowdStrikeIntegrationDtoValue;
        _wizIntegrationDtoValue = wizIntegrationDtoValue;
        _unknownValue = unknownValue;
    }

    public static Integration IntegrationV2Dto(IntegrationV2Dto value) =>
        new(Optional<IntegrationV2Dto>.Some(value), default, default, default);

    public static Integration CrowdStrikeIntegrationDto(CrowdStrikeIntegrationDto value) =>
        new(default, Optional<CrowdStrikeIntegrationDto>.Some(value), default, default);

    public static Integration WizIntegrationDto(WizIntegrationDto value) =>
        new(default, default, Optional<WizIntegrationDto>.Some(value), default);

    internal static Integration Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetIntegrationV2Dto([NotNullWhen(true)] out IntegrationV2Dto? value) =>
        _integrationV2DtoValue.TryGetValue(out value);

    public bool TryGetCrowdStrikeIntegrationDto([NotNullWhen(true)] out CrowdStrikeIntegrationDto? value) =>
        _crowdStrikeIntegrationDtoValue.TryGetValue(out value);

    public bool TryGetWizIntegrationDto([NotNullWhen(true)] out WizIntegrationDto? value) =>
        _wizIntegrationDtoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Integration(IntegrationV2Dto value) => IntegrationV2Dto(value);

    public static implicit operator Integration(CrowdStrikeIntegrationDto value) => CrowdStrikeIntegrationDto(value);

    public static implicit operator Integration(WizIntegrationDto value) => WizIntegrationDto(value);

    public TResult Match<TResult>(Func<IntegrationV2Dto, TResult> onIntegrationV2Dto,
        Func<CrowdStrikeIntegrationDto, TResult> onCrowdStrikeIntegrationDto,
        Func<WizIntegrationDto, TResult> onWizIntegrationDto,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetIntegrationV2Dto(out var integrationV2DtoValue) => onIntegrationV2Dto(integrationV2DtoValue),
            _ when TryGetCrowdStrikeIntegrationDto(
                out var crowdStrikeIntegrationDtoValue) => onCrowdStrikeIntegrationDto(crowdStrikeIntegrationDtoValue),
            _ when TryGetWizIntegrationDto(out var wizIntegrationDtoValue) => onWizIntegrationDto(
                wizIntegrationDtoValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Integration)} holds no value.")
        };

    public void Match(Action<IntegrationV2Dto> onIntegrationV2Dto,
        Action<CrowdStrikeIntegrationDto> onCrowdStrikeIntegrationDto,
        Action<WizIntegrationDto> onWizIntegrationDto,
        Action<JsonElement> otherwise)
    {
        if (TryGetIntegrationV2Dto(out var integrationV2DtoValue)) onIntegrationV2Dto(integrationV2DtoValue);
        else if (TryGetCrowdStrikeIntegrationDto(out var crowdStrikeIntegrationDtoValue)) onCrowdStrikeIntegrationDto(
            crowdStrikeIntegrationDtoValue);
        else if (TryGetWizIntegrationDto(out var wizIntegrationDtoValue)) onWizIntegrationDto(wizIntegrationDtoValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Integration)} holds no value.");
    }

    public virtual bool Equals(Integration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetIntegrationV2Dto(out var value) => other.TryGetIntegrationV2Dto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCrowdStrikeIntegrationDto(out var value) => other.TryGetCrowdStrikeIntegrationDto(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWizIntegrationDto(out var value) => other.TryGetWizIntegrationDto(out var otherValue)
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

        if (TryGetIntegrationV2Dto(out var integrationV2DtoValue))
        {
            hash.Add(0);
            hash.AddValue(integrationV2DtoValue);
        }
        else if (TryGetCrowdStrikeIntegrationDto(out var crowdStrikeIntegrationDtoValue))
        {
            hash.Add(1);
            hash.AddValue(crowdStrikeIntegrationDtoValue);
        }
        else if (TryGetWizIntegrationDto(out var wizIntegrationDtoValue))
        {
            hash.Add(2);
            hash.AddValue(wizIntegrationDtoValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class IntegrationConverter : JsonConverter<Integration>
{
    public override Integration Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IntegrationV2Dto>(root, options, out var integrationV2DtoValue))
        {
            return Integration.IntegrationV2Dto(integrationV2DtoValue);
        }
        if (JsonSerializer.TryDeserialize<CrowdStrikeIntegrationDto>(
            root,
            options,
            out var crowdStrikeIntegrationDtoValue))
        {
            return Integration.CrowdStrikeIntegrationDto(crowdStrikeIntegrationDtoValue);
        }
        if (JsonSerializer.TryDeserialize<WizIntegrationDto>(root, options, out var wizIntegrationDtoValue))
        {
            return Integration.WizIntegrationDto(wizIntegrationDtoValue);
        }
        return Integration.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Integration value, JsonSerializerOptions options)
    {
        if (value.TryGetIntegrationV2Dto(out var integrationV2DtoValue))
        {
            JsonSerializer.Serialize(writer, integrationV2DtoValue, options);
        }
        else if (value.TryGetCrowdStrikeIntegrationDto(out var crowdStrikeIntegrationDtoValue))
        {
            JsonSerializer.Serialize(writer, crowdStrikeIntegrationDtoValue, options);
        }
        else if (value.TryGetWizIntegrationDto(out var wizIntegrationDtoValue))
        {
            JsonSerializer.Serialize(writer, wizIntegrationDtoValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Integration)} contains no valid value to serialize.");
        }
    }
}
