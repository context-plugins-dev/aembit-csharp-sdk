using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;
using Aembit.Core.Models;
using Aembit.Models.AllOf;

namespace Aembit.Models.AnyOf;

/// <summary>
/// Individual Content Security
/// </summary>
[JsonConverter(typeof(ApiV1ContentSecurityResponseConverter))]
public record ApiV1ContentSecurityResponse
{
    private readonly Optional<CrowdStrikeAidrContentSecurityDto> _crowdStrikeAidrContentSecurityDtoValue;

    private readonly Optional<ContentSecurityDto> _contentSecurityDtoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1ContentSecurityResponse(Optional<CrowdStrikeAidrContentSecurityDto> crowdStrikeAidrContentSecurityDtoValue,
        Optional<ContentSecurityDto> contentSecurityDtoValue,
        Optional<UnknownArm> unknownValue)
    {
        _crowdStrikeAidrContentSecurityDtoValue = crowdStrikeAidrContentSecurityDtoValue;
        _contentSecurityDtoValue = contentSecurityDtoValue;
        _unknownValue = unknownValue;
    }

    public static ApiV1ContentSecurityResponse CrowdStrikeAidrContentSecurityDto(CrowdStrikeAidrContentSecurityDto value) =>
        new(Optional<CrowdStrikeAidrContentSecurityDto>.Some(value), default, default);

    public static ApiV1ContentSecurityResponse ContentSecurityDto(ContentSecurityDto value) =>
        new(default, Optional<ContentSecurityDto>.Some(value), default);

    internal static ApiV1ContentSecurityResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetCrowdStrikeAidrContentSecurityDto([NotNullWhen(true)] out CrowdStrikeAidrContentSecurityDto? value) =>
        _crowdStrikeAidrContentSecurityDtoValue.TryGetValue(out value);

    public bool TryGetContentSecurityDto([NotNullWhen(true)] out ContentSecurityDto? value) =>
        _contentSecurityDtoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1ContentSecurityResponse(CrowdStrikeAidrContentSecurityDto value) =>
        CrowdStrikeAidrContentSecurityDto(value);

    public static implicit operator ApiV1ContentSecurityResponse(ContentSecurityDto value) => ContentSecurityDto(value);

    public TResult Match<TResult>(Func<CrowdStrikeAidrContentSecurityDto, TResult> onCrowdStrikeAidrContentSecurityDto,
        Func<ContentSecurityDto, TResult> onContentSecurityDto,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCrowdStrikeAidrContentSecurityDto(
                out var crowdStrikeAidrContentSecurityDtoValue) => onCrowdStrikeAidrContentSecurityDto(
                crowdStrikeAidrContentSecurityDtoValue),
            _ when TryGetContentSecurityDto(out var contentSecurityDtoValue) => onContentSecurityDto(
                contentSecurityDtoValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV1ContentSecurityResponse)} holds no value.")
        };

    public void Match(Action<CrowdStrikeAidrContentSecurityDto> onCrowdStrikeAidrContentSecurityDto,
        Action<ContentSecurityDto> onContentSecurityDto,
        Action<JsonElement> otherwise)
    {
        if (TryGetCrowdStrikeAidrContentSecurityDto(
            out var crowdStrikeAidrContentSecurityDtoValue)) onCrowdStrikeAidrContentSecurityDto(
            crowdStrikeAidrContentSecurityDtoValue);
        else if (TryGetContentSecurityDto(out var contentSecurityDtoValue)) onContentSecurityDto(
            contentSecurityDtoValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV1ContentSecurityResponse)} holds no value.");
    }

    public virtual bool Equals(ApiV1ContentSecurityResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetCrowdStrikeAidrContentSecurityDto(
                out var value) => other.TryGetCrowdStrikeAidrContentSecurityDto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetContentSecurityDto(out var value) => other.TryGetContentSecurityDto(out var otherValue)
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

        if (TryGetCrowdStrikeAidrContentSecurityDto(out var crowdStrikeAidrContentSecurityDtoValue))
        {
            hash.Add(0);
            hash.AddValue(crowdStrikeAidrContentSecurityDtoValue);
        }
        else if (TryGetContentSecurityDto(out var contentSecurityDtoValue))
        {
            hash.Add(1);
            hash.AddValue(contentSecurityDtoValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ApiV1ContentSecurityResponseConverter : JsonConverter<ApiV1ContentSecurityResponse>
{
    public override ApiV1ContentSecurityResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<CrowdStrikeAidrContentSecurityDto>(
            root,
            options,
            out var crowdStrikeAidrContentSecurityDtoValue))
        {
            return ApiV1ContentSecurityResponse.CrowdStrikeAidrContentSecurityDto(
                crowdStrikeAidrContentSecurityDtoValue);
        }
        if (JsonSerializer.TryDeserialize<ContentSecurityDto>(root, options, out var contentSecurityDtoValue))
        {
            return ApiV1ContentSecurityResponse.ContentSecurityDto(contentSecurityDtoValue);
        }
        return ApiV1ContentSecurityResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ApiV1ContentSecurityResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetCrowdStrikeAidrContentSecurityDto(out var crowdStrikeAidrContentSecurityDtoValue))
        {
            JsonSerializer.Serialize(writer, crowdStrikeAidrContentSecurityDtoValue, options);
        }
        else if (value.TryGetContentSecurityDto(out var contentSecurityDtoValue))
        {
            JsonSerializer.Serialize(writer, contentSecurityDtoValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ApiV1ContentSecurityResponse)} contains no valid value to serialize.");
        }
    }
}
