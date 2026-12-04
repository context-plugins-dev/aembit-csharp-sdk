using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of LogStreamDTO, LogStreamSplunkDestinationDTO.
/// </summary>
[JsonConverter(typeof(LogStreamSplunkDestinationDtoConverter))]
public record LogStreamSplunkDestinationDto
{
    public required LogStreamDto LogStreamDto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required LogStreamSplunkDestinationDtoProperties LogStreamSplunkDestinationDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out LogStreamDto logStreamDto,
        out LogStreamSplunkDestinationDtoProperties logStreamSplunkDestinationDtoProperties)
    {
        logStreamDto = LogStreamDto;
        logStreamSplunkDestinationDtoProperties = LogStreamSplunkDestinationDtoProperties;
    }

    public static implicit operator LogStreamDto(LogStreamSplunkDestinationDto value) => value.LogStreamDto;

    public static implicit operator LogStreamSplunkDestinationDtoProperties(LogStreamSplunkDestinationDto value) =>
        value.LogStreamSplunkDestinationDtoProperties;
}

file class LogStreamSplunkDestinationDtoConverter : JsonConverter<LogStreamSplunkDestinationDto>
{
    public override LogStreamSplunkDestinationDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var logStreamDto = root.Deserialize<LogStreamDto>(options) ??
            throw new JsonException("Failed to deserialize LogStreamDto");
        var logStreamSplunkDestinationDtoProperties = root.Deserialize<LogStreamSplunkDestinationDtoProperties>(
            options) ??
            throw new JsonException("Failed to deserialize LogStreamSplunkDestinationDtoProperties");
        return new LogStreamSplunkDestinationDto
        {
            LogStreamDto = logStreamDto,
            LogStreamSplunkDestinationDtoProperties = logStreamSplunkDestinationDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer,
        LogStreamSplunkDestinationDto value,
        JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.LogStreamSplunkDestinationDtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.LogStreamDto, options), written);
        writer.WriteEndObject();
    }
}
