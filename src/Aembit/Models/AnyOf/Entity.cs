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
[JsonConverter(typeof(EntityConverter))]
public record Entity
{
    private readonly Optional<ContentSecurityDto> _contentSecurityDtoValue;

    private readonly Optional<CrowdStrikeAidrContentSecurityDto> _crowdStrikeAidrContentSecurityDtoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Entity(Optional<ContentSecurityDto> contentSecurityDtoValue,
        Optional<CrowdStrikeAidrContentSecurityDto> crowdStrikeAidrContentSecurityDtoValue,
        Optional<UnknownArm> unknownValue)
    {
        _contentSecurityDtoValue = contentSecurityDtoValue;
        _crowdStrikeAidrContentSecurityDtoValue = crowdStrikeAidrContentSecurityDtoValue;
        _unknownValue = unknownValue;
    }

    public static Entity ContentSecurityDto(ContentSecurityDto value) =>
        new(Optional<ContentSecurityDto>.Some(value), default, default);

    public static Entity CrowdStrikeAidrContentSecurityDto(CrowdStrikeAidrContentSecurityDto value) =>
        new(default, Optional<CrowdStrikeAidrContentSecurityDto>.Some(value), default);

    internal static Entity Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetContentSecurityDto([NotNullWhen(true)] out ContentSecurityDto? value) =>
        _contentSecurityDtoValue.TryGetValue(out value);

    public bool TryGetCrowdStrikeAidrContentSecurityDto([NotNullWhen(true)] out CrowdStrikeAidrContentSecurityDto? value) =>
        _crowdStrikeAidrContentSecurityDtoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Entity(ContentSecurityDto value) => ContentSecurityDto(value);

    public static implicit operator Entity(CrowdStrikeAidrContentSecurityDto value) =>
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
            _ => throw new InvalidOperationException($"{nameof(Entity)} holds no value.")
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
        else throw new InvalidOperationException($"{nameof(Entity)} holds no value.");
    }
}

file sealed class EntityConverter : JsonConverter<Entity>
{
    public override Entity Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ContentSecurityDto>(root, options, out var contentSecurityDtoValue))
        {
            return Entity.ContentSecurityDto(contentSecurityDtoValue);
        }
        if (JsonSerializer.TryDeserialize<CrowdStrikeAidrContentSecurityDto>(
            root,
            options,
            out var crowdStrikeAidrContentSecurityDtoValue))
        {
            return Entity.CrowdStrikeAidrContentSecurityDto(crowdStrikeAidrContentSecurityDtoValue);
        }
        return Entity.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Entity value, JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(Entity)} contains no valid value to serialize.");
        }
    }
}
