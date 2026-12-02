using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;
using Aembit.Core.Models;
using Aembit.Models.AllOf;

namespace Aembit.Models.AnyOf;

/// <summary>
/// Individual Log Stream
/// </summary>
[JsonConverter(typeof(ApiV1LogStreamsResponseConverter))]
public record ApiV1LogStreamsResponse
{
    private readonly Optional<LogStreamAwss3DestinationDto> _logStreamAwss3DestinationDtoValue;

    private readonly Optional<LogStreamGcsBucketDestinationDto> _logStreamGcsBucketDestinationDtoValue;

    private readonly Optional<LogStreamCrowdstrikeDestinationDto> _logStreamCrowdstrikeDestinationDtoValue;

    private readonly Optional<LogStreamSplunkDestinationDto> _logStreamSplunkDestinationDtoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1LogStreamsResponse(Optional<LogStreamAwss3DestinationDto> logStreamAwss3DestinationDtoValue,
        Optional<LogStreamGcsBucketDestinationDto> logStreamGcsBucketDestinationDtoValue,
        Optional<LogStreamCrowdstrikeDestinationDto> logStreamCrowdstrikeDestinationDtoValue,
        Optional<LogStreamSplunkDestinationDto> logStreamSplunkDestinationDtoValue,
        Optional<UnknownArm> unknownValue)
    {
        _logStreamAwss3DestinationDtoValue = logStreamAwss3DestinationDtoValue;
        _logStreamGcsBucketDestinationDtoValue = logStreamGcsBucketDestinationDtoValue;
        _logStreamCrowdstrikeDestinationDtoValue = logStreamCrowdstrikeDestinationDtoValue;
        _logStreamSplunkDestinationDtoValue = logStreamSplunkDestinationDtoValue;
        _unknownValue = unknownValue;
    }

    public static ApiV1LogStreamsResponse LogStreamAwss3DestinationDto(LogStreamAwss3DestinationDto value) =>
        new(Optional<LogStreamAwss3DestinationDto>.Some(value), default, default, default, default);

    public static ApiV1LogStreamsResponse LogStreamGcsBucketDestinationDto(LogStreamGcsBucketDestinationDto value) =>
        new(default, Optional<LogStreamGcsBucketDestinationDto>.Some(value), default, default, default);

    public static ApiV1LogStreamsResponse LogStreamCrowdstrikeDestinationDto(LogStreamCrowdstrikeDestinationDto value) =>
        new(default, default, Optional<LogStreamCrowdstrikeDestinationDto>.Some(value), default, default);

    public static ApiV1LogStreamsResponse LogStreamSplunkDestinationDto(LogStreamSplunkDestinationDto value) =>
        new(default, default, default, Optional<LogStreamSplunkDestinationDto>.Some(value), default);

    internal static ApiV1LogStreamsResponse Unknown(JsonElement value) =>
        new(default, default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetLogStreamAwss3DestinationDto([NotNullWhen(true)] out LogStreamAwss3DestinationDto? value) =>
        _logStreamAwss3DestinationDtoValue.TryGetValue(out value);

    public bool TryGetLogStreamGcsBucketDestinationDto([NotNullWhen(true)] out LogStreamGcsBucketDestinationDto? value) =>
        _logStreamGcsBucketDestinationDtoValue.TryGetValue(out value);

    public bool TryGetLogStreamCrowdstrikeDestinationDto([NotNullWhen(true)] out LogStreamCrowdstrikeDestinationDto? value) =>
        _logStreamCrowdstrikeDestinationDtoValue.TryGetValue(out value);

    public bool TryGetLogStreamSplunkDestinationDto([NotNullWhen(true)] out LogStreamSplunkDestinationDto? value) =>
        _logStreamSplunkDestinationDtoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1LogStreamsResponse(LogStreamAwss3DestinationDto value) =>
        LogStreamAwss3DestinationDto(value);

    public static implicit operator ApiV1LogStreamsResponse(LogStreamGcsBucketDestinationDto value) =>
        LogStreamGcsBucketDestinationDto(value);

    public static implicit operator ApiV1LogStreamsResponse(LogStreamCrowdstrikeDestinationDto value) =>
        LogStreamCrowdstrikeDestinationDto(value);

    public static implicit operator ApiV1LogStreamsResponse(LogStreamSplunkDestinationDto value) =>
        LogStreamSplunkDestinationDto(value);

    public TResult Match<TResult>(Func<LogStreamAwss3DestinationDto, TResult> onLogStreamAwss3DestinationDto,
        Func<LogStreamGcsBucketDestinationDto, TResult> onLogStreamGcsBucketDestinationDto,
        Func<LogStreamCrowdstrikeDestinationDto, TResult> onLogStreamCrowdstrikeDestinationDto,
        Func<LogStreamSplunkDestinationDto, TResult> onLogStreamSplunkDestinationDto,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetLogStreamAwss3DestinationDto(
                out var logStreamAwss3DestinationDtoValue) => onLogStreamAwss3DestinationDto(
                logStreamAwss3DestinationDtoValue),
            _ when TryGetLogStreamGcsBucketDestinationDto(
                out var logStreamGcsBucketDestinationDtoValue) => onLogStreamGcsBucketDestinationDto(
                logStreamGcsBucketDestinationDtoValue),
            _ when TryGetLogStreamCrowdstrikeDestinationDto(
                out var logStreamCrowdstrikeDestinationDtoValue) => onLogStreamCrowdstrikeDestinationDto(
                logStreamCrowdstrikeDestinationDtoValue),
            _ when TryGetLogStreamSplunkDestinationDto(
                out var logStreamSplunkDestinationDtoValue) => onLogStreamSplunkDestinationDto(
                logStreamSplunkDestinationDtoValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV1LogStreamsResponse)} holds no value.")
        };

    public void Match(Action<LogStreamAwss3DestinationDto> onLogStreamAwss3DestinationDto,
        Action<LogStreamGcsBucketDestinationDto> onLogStreamGcsBucketDestinationDto,
        Action<LogStreamCrowdstrikeDestinationDto> onLogStreamCrowdstrikeDestinationDto,
        Action<LogStreamSplunkDestinationDto> onLogStreamSplunkDestinationDto,
        Action<JsonElement> otherwise)
    {
        if (TryGetLogStreamAwss3DestinationDto(
            out var logStreamAwss3DestinationDtoValue)) onLogStreamAwss3DestinationDto(
            logStreamAwss3DestinationDtoValue);
        else if (TryGetLogStreamGcsBucketDestinationDto(
            out var logStreamGcsBucketDestinationDtoValue)) onLogStreamGcsBucketDestinationDto(
            logStreamGcsBucketDestinationDtoValue);
        else if (TryGetLogStreamCrowdstrikeDestinationDto(
            out var logStreamCrowdstrikeDestinationDtoValue)) onLogStreamCrowdstrikeDestinationDto(
            logStreamCrowdstrikeDestinationDtoValue);
        else if (TryGetLogStreamSplunkDestinationDto(
            out var logStreamSplunkDestinationDtoValue)) onLogStreamSplunkDestinationDto(
            logStreamSplunkDestinationDtoValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV1LogStreamsResponse)} holds no value.");
    }
}

file sealed class ApiV1LogStreamsResponseConverter : JsonConverter<ApiV1LogStreamsResponse>
{
    public override ApiV1LogStreamsResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<LogStreamAwss3DestinationDto>(
            root,
            options,
            out var logStreamAwss3DestinationDtoValue))
        {
            return ApiV1LogStreamsResponse.LogStreamAwss3DestinationDto(logStreamAwss3DestinationDtoValue);
        }
        if (JsonSerializer.TryDeserialize<LogStreamGcsBucketDestinationDto>(
            root,
            options,
            out var logStreamGcsBucketDestinationDtoValue))
        {
            return ApiV1LogStreamsResponse.LogStreamGcsBucketDestinationDto(logStreamGcsBucketDestinationDtoValue);
        }
        if (JsonSerializer.TryDeserialize<LogStreamCrowdstrikeDestinationDto>(
            root,
            options,
            out var logStreamCrowdstrikeDestinationDtoValue))
        {
            return ApiV1LogStreamsResponse.LogStreamCrowdstrikeDestinationDto(logStreamCrowdstrikeDestinationDtoValue);
        }
        if (JsonSerializer.TryDeserialize<LogStreamSplunkDestinationDto>(
            root,
            options,
            out var logStreamSplunkDestinationDtoValue))
        {
            return ApiV1LogStreamsResponse.LogStreamSplunkDestinationDto(logStreamSplunkDestinationDtoValue);
        }
        return ApiV1LogStreamsResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ApiV1LogStreamsResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetLogStreamAwss3DestinationDto(out var logStreamAwss3DestinationDtoValue))
        {
            JsonSerializer.Serialize(writer, logStreamAwss3DestinationDtoValue, options);
        }
        else if (value.TryGetLogStreamGcsBucketDestinationDto(out var logStreamGcsBucketDestinationDtoValue))
        {
            JsonSerializer.Serialize(writer, logStreamGcsBucketDestinationDtoValue, options);
        }
        else if (value.TryGetLogStreamCrowdstrikeDestinationDto(out var logStreamCrowdstrikeDestinationDtoValue))
        {
            JsonSerializer.Serialize(writer, logStreamCrowdstrikeDestinationDtoValue, options);
        }
        else if (value.TryGetLogStreamSplunkDestinationDto(out var logStreamSplunkDestinationDtoValue))
        {
            JsonSerializer.Serialize(writer, logStreamSplunkDestinationDtoValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ApiV1LogStreamsResponse)} contains no valid value to serialize.");
        }
    }
}
