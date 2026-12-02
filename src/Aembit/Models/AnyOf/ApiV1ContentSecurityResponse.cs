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
    private readonly Optional<ContentSecurityDto> _contentSecurityDtoValue;

    private readonly Optional<CrowdStrikeAidrContentSecurityDto> _crowdStrikeAidrContentSecurityDtoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1ContentSecurityResponse(Optional<ContentSecurityDto> contentSecurityDtoValue,
        Optional<CrowdStrikeAidrContentSecurityDto> crowdStrikeAidrContentSecurityDtoValue,
        Optional<UnknownArm> unknownValue)
    {
        _contentSecurityDtoValue = contentSecurityDtoValue;
        _crowdStrikeAidrContentSecurityDtoValue = crowdStrikeAidrContentSecurityDtoValue;
        _unknownValue = unknownValue;
    }

    public static ApiV1ContentSecurityResponse ContentSecurityDto(ContentSecurityDto value) =>
        new(Optional<ContentSecurityDto>.Some(value), default, default);

    public static ApiV1ContentSecurityResponse CrowdStrikeAidrContentSecurityDto(CrowdStrikeAidrContentSecurityDto value) =>
        new(default, Optional<CrowdStrikeAidrContentSecurityDto>.Some(value), default);

    internal static ApiV1ContentSecurityResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetContentSecurityDto([NotNullWhen(true)] out ContentSecurityDto? value) =>
        _contentSecurityDtoValue.TryGetValue(out value);

    public bool TryGetCrowdStrikeAidrContentSecurityDto([NotNullWhen(true)] out CrowdStrikeAidrContentSecurityDto? value) =>
        _crowdStrikeAidrContentSecurityDtoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1ContentSecurityResponse(ContentSecurityDto value) => ContentSecurityDto(value);

    public static implicit operator ApiV1ContentSecurityResponse(CrowdStrikeAidrContentSecurityDto value) =>
        CrowdStrikeAidrContentSecurityDto(value);

    public TResult Match<TResult>(Func<ContentSecurityDto, TResult> onContentSecurityDto,
        Func<CrowdStrikeAidrContentSecurityDto, TResult> onCrowdStrikeAidrContentSecurityDto,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContentSecurityDto(out var contentSecurityDtoValue) => onContentSecurityDto(
                contentSecurityDtoValue),
            _ when TryGetCrowdStrikeAidrContentSecurityDto(
                out var crowdStrikeAidrContentSecurityDtoValue) => onCrowdStrikeAidrContentSecurityDto(
                crowdStrikeAidrContentSecurityDtoValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV1ContentSecurityResponse)} holds no value.")
        };

    public void Match(Action<ContentSecurityDto> onContentSecurityDto,
        Action<CrowdStrikeAidrContentSecurityDto> onCrowdStrikeAidrContentSecurityDto,
        Action<JsonElement> otherwise)
    {
        if (TryGetContentSecurityDto(out var contentSecurityDtoValue)) onContentSecurityDto(contentSecurityDtoValue);
        else if (TryGetCrowdStrikeAidrContentSecurityDto(
            out var crowdStrikeAidrContentSecurityDtoValue)) onCrowdStrikeAidrContentSecurityDto(
            crowdStrikeAidrContentSecurityDtoValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV1ContentSecurityResponse)} holds no value.");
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
        if (JsonSerializer.TryDeserialize<ContentSecurityDto>(root, options, out var contentSecurityDtoValue))
        {
            return ApiV1ContentSecurityResponse.ContentSecurityDto(contentSecurityDtoValue);
        }
        if (JsonSerializer.TryDeserialize<CrowdStrikeAidrContentSecurityDto>(
            root,
            options,
            out var crowdStrikeAidrContentSecurityDtoValue))
        {
            return ApiV1ContentSecurityResponse.CrowdStrikeAidrContentSecurityDto(
                crowdStrikeAidrContentSecurityDtoValue);
        }
        return ApiV1ContentSecurityResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ApiV1ContentSecurityResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetContentSecurityDto(out var contentSecurityDtoValue))
        {
            JsonSerializer.Serialize(writer, contentSecurityDtoValue, options);
        }
        else if (value.TryGetCrowdStrikeAidrContentSecurityDto(out var crowdStrikeAidrContentSecurityDtoValue))
        {
            JsonSerializer.Serialize(writer, crowdStrikeAidrContentSecurityDtoValue, options);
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
