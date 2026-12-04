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
[JsonConverter(typeof(LogStreamConverter))]
public record LogStream
{
    private readonly Optional<LogStreamCrowdstrikeDestinationDto> _logStreamCrowdstrikeDestinationDtoValue;

    private readonly Optional<LogStreamSplunkDestinationDto> _logStreamSplunkDestinationDtoValue;

    private readonly Optional<LogStreamAwss3DestinationDto> _logStreamAwss3DestinationDtoValue;

    private readonly Optional<LogStreamGcsBucketDestinationDto> _logStreamGcsBucketDestinationDtoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private LogStream(Optional<LogStreamCrowdstrikeDestinationDto> logStreamCrowdstrikeDestinationDtoValue,
        Optional<LogStreamSplunkDestinationDto> logStreamSplunkDestinationDtoValue,
        Optional<LogStreamAwss3DestinationDto> logStreamAwss3DestinationDtoValue,
        Optional<LogStreamGcsBucketDestinationDto> logStreamGcsBucketDestinationDtoValue,
        Optional<UnknownArm> unknownValue)
    {
        _logStreamCrowdstrikeDestinationDtoValue = logStreamCrowdstrikeDestinationDtoValue;
        _logStreamSplunkDestinationDtoValue = logStreamSplunkDestinationDtoValue;
        _logStreamAwss3DestinationDtoValue = logStreamAwss3DestinationDtoValue;
        _logStreamGcsBucketDestinationDtoValue = logStreamGcsBucketDestinationDtoValue;
        _unknownValue = unknownValue;
    }

    public static LogStream LogStreamCrowdstrikeDestinationDto(LogStreamCrowdstrikeDestinationDto value) =>
        new(Optional<LogStreamCrowdstrikeDestinationDto>.Some(value), default, default, default, default);

    public static LogStream LogStreamSplunkDestinationDto(LogStreamSplunkDestinationDto value) =>
        new(default, Optional<LogStreamSplunkDestinationDto>.Some(value), default, default, default);

    public static LogStream LogStreamAwss3DestinationDto(LogStreamAwss3DestinationDto value) =>
        new(default, default, Optional<LogStreamAwss3DestinationDto>.Some(value), default, default);

    public static LogStream LogStreamGcsBucketDestinationDto(LogStreamGcsBucketDestinationDto value) =>
        new(default, default, default, Optional<LogStreamGcsBucketDestinationDto>.Some(value), default);

    internal static LogStream Unknown(JsonElement value) =>
        new(default, default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetLogStreamCrowdstrikeDestinationDto([NotNullWhen(true)] out LogStreamCrowdstrikeDestinationDto? value) =>
        _logStreamCrowdstrikeDestinationDtoValue.TryGetValue(out value);

    public bool TryGetLogStreamSplunkDestinationDto([NotNullWhen(true)] out LogStreamSplunkDestinationDto? value) =>
        _logStreamSplunkDestinationDtoValue.TryGetValue(out value);

    public bool TryGetLogStreamAwss3DestinationDto([NotNullWhen(true)] out LogStreamAwss3DestinationDto? value) =>
        _logStreamAwss3DestinationDtoValue.TryGetValue(out value);

    public bool TryGetLogStreamGcsBucketDestinationDto([NotNullWhen(true)] out LogStreamGcsBucketDestinationDto? value) =>
        _logStreamGcsBucketDestinationDtoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator LogStream(LogStreamCrowdstrikeDestinationDto value) =>
        LogStreamCrowdstrikeDestinationDto(value);

    public static implicit operator LogStream(LogStreamSplunkDestinationDto value) =>
        LogStreamSplunkDestinationDto(value);

    public static implicit operator LogStream(LogStreamAwss3DestinationDto value) =>
        LogStreamAwss3DestinationDto(value);

    public static implicit operator LogStream(LogStreamGcsBucketDestinationDto value) =>
        LogStreamGcsBucketDestinationDto(value);

    public TResult Match<TResult>(Func<LogStreamCrowdstrikeDestinationDto, TResult> onLogStreamCrowdstrikeDestinationDto,
        Func<LogStreamSplunkDestinationDto, TResult> onLogStreamSplunkDestinationDto,
        Func<LogStreamAwss3DestinationDto, TResult> onLogStreamAwss3DestinationDto,
        Func<LogStreamGcsBucketDestinationDto, TResult> onLogStreamGcsBucketDestinationDto,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetLogStreamCrowdstrikeDestinationDto(
                out var logStreamCrowdstrikeDestinationDtoValue) => onLogStreamCrowdstrikeDestinationDto(
                logStreamCrowdstrikeDestinationDtoValue),
            _ when TryGetLogStreamSplunkDestinationDto(
                out var logStreamSplunkDestinationDtoValue) => onLogStreamSplunkDestinationDto(
                logStreamSplunkDestinationDtoValue),
            _ when TryGetLogStreamAwss3DestinationDto(
                out var logStreamAwss3DestinationDtoValue) => onLogStreamAwss3DestinationDto(
                logStreamAwss3DestinationDtoValue),
            _ when TryGetLogStreamGcsBucketDestinationDto(
                out var logStreamGcsBucketDestinationDtoValue) => onLogStreamGcsBucketDestinationDto(
                logStreamGcsBucketDestinationDtoValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(LogStream)} holds no value.")
        };

    public void Match(Action<LogStreamCrowdstrikeDestinationDto> onLogStreamCrowdstrikeDestinationDto,
        Action<LogStreamSplunkDestinationDto> onLogStreamSplunkDestinationDto,
        Action<LogStreamAwss3DestinationDto> onLogStreamAwss3DestinationDto,
        Action<LogStreamGcsBucketDestinationDto> onLogStreamGcsBucketDestinationDto,
        Action<JsonElement> otherwise)
    {
        if (TryGetLogStreamCrowdstrikeDestinationDto(
            out var logStreamCrowdstrikeDestinationDtoValue)) onLogStreamCrowdstrikeDestinationDto(
            logStreamCrowdstrikeDestinationDtoValue);
        else if (TryGetLogStreamSplunkDestinationDto(
            out var logStreamSplunkDestinationDtoValue)) onLogStreamSplunkDestinationDto(
            logStreamSplunkDestinationDtoValue);
        else if (TryGetLogStreamAwss3DestinationDto(
            out var logStreamAwss3DestinationDtoValue)) onLogStreamAwss3DestinationDto(
            logStreamAwss3DestinationDtoValue);
        else if (TryGetLogStreamGcsBucketDestinationDto(
            out var logStreamGcsBucketDestinationDtoValue)) onLogStreamGcsBucketDestinationDto(
            logStreamGcsBucketDestinationDtoValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(LogStream)} holds no value.");
    }

    public virtual bool Equals(LogStream? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetLogStreamCrowdstrikeDestinationDto(
                out var value) => other.TryGetLogStreamCrowdstrikeDestinationDto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetLogStreamSplunkDestinationDto(out var value) => other.TryGetLogStreamSplunkDestinationDto(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetLogStreamAwss3DestinationDto(out var value) => other.TryGetLogStreamAwss3DestinationDto(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetLogStreamGcsBucketDestinationDto(
                out var value) => other.TryGetLogStreamGcsBucketDestinationDto(out var otherValue)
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

        if (TryGetLogStreamCrowdstrikeDestinationDto(out var logStreamCrowdstrikeDestinationDtoValue))
        {
            hash.Add(0);
            hash.AddValue(logStreamCrowdstrikeDestinationDtoValue);
        }
        else if (TryGetLogStreamSplunkDestinationDto(out var logStreamSplunkDestinationDtoValue))
        {
            hash.Add(1);
            hash.AddValue(logStreamSplunkDestinationDtoValue);
        }
        else if (TryGetLogStreamAwss3DestinationDto(out var logStreamAwss3DestinationDtoValue))
        {
            hash.Add(2);
            hash.AddValue(logStreamAwss3DestinationDtoValue);
        }
        else if (TryGetLogStreamGcsBucketDestinationDto(out var logStreamGcsBucketDestinationDtoValue))
        {
            hash.Add(3);
            hash.AddValue(logStreamGcsBucketDestinationDtoValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(4);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class LogStreamConverter : JsonConverter<LogStream>
{
    public override LogStream Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<LogStreamCrowdstrikeDestinationDto>(
            root,
            options,
            out var logStreamCrowdstrikeDestinationDtoValue))
        {
            return LogStream.LogStreamCrowdstrikeDestinationDto(logStreamCrowdstrikeDestinationDtoValue);
        }
        if (JsonSerializer.TryDeserialize<LogStreamSplunkDestinationDto>(
            root,
            options,
            out var logStreamSplunkDestinationDtoValue))
        {
            return LogStream.LogStreamSplunkDestinationDto(logStreamSplunkDestinationDtoValue);
        }
        if (JsonSerializer.TryDeserialize<LogStreamAwss3DestinationDto>(
            root,
            options,
            out var logStreamAwss3DestinationDtoValue))
        {
            return LogStream.LogStreamAwss3DestinationDto(logStreamAwss3DestinationDtoValue);
        }
        if (JsonSerializer.TryDeserialize<LogStreamGcsBucketDestinationDto>(
            root,
            options,
            out var logStreamGcsBucketDestinationDtoValue))
        {
            return LogStream.LogStreamGcsBucketDestinationDto(logStreamGcsBucketDestinationDtoValue);
        }
        return LogStream.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, LogStream value, JsonSerializerOptions options)
    {
        if (value.TryGetLogStreamCrowdstrikeDestinationDto(out var logStreamCrowdstrikeDestinationDtoValue))
        {
            JsonSerializer.Serialize(writer, logStreamCrowdstrikeDestinationDtoValue, options);
        }
        else if (value.TryGetLogStreamSplunkDestinationDto(out var logStreamSplunkDestinationDtoValue))
        {
            JsonSerializer.Serialize(writer, logStreamSplunkDestinationDtoValue, options);
        }
        else if (value.TryGetLogStreamAwss3DestinationDto(out var logStreamAwss3DestinationDtoValue))
        {
            JsonSerializer.Serialize(writer, logStreamAwss3DestinationDtoValue, options);
        }
        else if (value.TryGetLogStreamGcsBucketDestinationDto(out var logStreamGcsBucketDestinationDtoValue))
        {
            JsonSerializer.Serialize(writer, logStreamGcsBucketDestinationDtoValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(LogStream)} contains no valid value to serialize.");
        }
    }
}
