using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of LogStreamDTO, LogStreamGCSBucketDestinationDTO.
/// </summary>
[JsonConverter(typeof(LogStreamGcsBucketDestinationDtoConverter))]
public record LogStreamGcsBucketDestinationDto
{
    public required LogStreamDto LogStreamDto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required LogStreamGcsBucketDestinationDtoProperties LogStreamGcsBucketDestinationDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out LogStreamDto logStreamDto,
        out LogStreamGcsBucketDestinationDtoProperties logStreamGcsBucketDestinationDtoProperties)
    {
        logStreamDto = LogStreamDto;
        logStreamGcsBucketDestinationDtoProperties = LogStreamGcsBucketDestinationDtoProperties;
    }

    public static implicit operator LogStreamDto(LogStreamGcsBucketDestinationDto value) => value.LogStreamDto;

    public static implicit operator LogStreamGcsBucketDestinationDtoProperties(LogStreamGcsBucketDestinationDto value) =>
        value.LogStreamGcsBucketDestinationDtoProperties;
}

file class LogStreamGcsBucketDestinationDtoConverter : JsonConverter<LogStreamGcsBucketDestinationDto>
{
    public override LogStreamGcsBucketDestinationDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var logStreamDto = root.Deserialize<LogStreamDto>(options) ??
            throw new JsonException("Failed to deserialize LogStreamDto");
        var logStreamGcsBucketDestinationDtoProperties = root.Deserialize<LogStreamGcsBucketDestinationDtoProperties>(
            options) ??
            throw new JsonException("Failed to deserialize LogStreamGcsBucketDestinationDtoProperties");
        return new LogStreamGcsBucketDestinationDto
        {
            LogStreamDto = logStreamDto,
            LogStreamGcsBucketDestinationDtoProperties = logStreamGcsBucketDestinationDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer,
        LogStreamGcsBucketDestinationDto value,
        JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.LogStreamGcsBucketDestinationDtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.LogStreamDto, options), written);
        writer.WriteEndObject();
    }
}
