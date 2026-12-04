using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of LogStreamDTO, LogStreamCrowdstrikeDestinationDTO.
/// </summary>
[JsonConverter(typeof(LogStreamCrowdstrikeDestinationDtoConverter))]
public record LogStreamCrowdstrikeDestinationDto
{
    public required LogStreamDto LogStreamDto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required LogStreamCrowdstrikeDestinationDtoProperties LogStreamCrowdstrikeDestinationDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out LogStreamDto logStreamDto,
        out LogStreamCrowdstrikeDestinationDtoProperties logStreamCrowdstrikeDestinationDtoProperties)
    {
        logStreamDto = LogStreamDto;
        logStreamCrowdstrikeDestinationDtoProperties = LogStreamCrowdstrikeDestinationDtoProperties;
    }

    public static implicit operator LogStreamDto(LogStreamCrowdstrikeDestinationDto value) => value.LogStreamDto;

    public static implicit operator LogStreamCrowdstrikeDestinationDtoProperties(LogStreamCrowdstrikeDestinationDto value) =>
        value.LogStreamCrowdstrikeDestinationDtoProperties;
}

file class LogStreamCrowdstrikeDestinationDtoConverter : JsonConverter<LogStreamCrowdstrikeDestinationDto>
{
    public override LogStreamCrowdstrikeDestinationDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var logStreamDto = root.Deserialize<LogStreamDto>(options) ??
            throw new JsonException("Failed to deserialize LogStreamDto");
        var logStreamCrowdstrikeDestinationDtoProperties = root.Deserialize<LogStreamCrowdstrikeDestinationDtoProperties>(
            options) ??
            throw new JsonException("Failed to deserialize LogStreamCrowdstrikeDestinationDtoProperties");
        return new LogStreamCrowdstrikeDestinationDto
        {
            LogStreamDto = logStreamDto,
            LogStreamCrowdstrikeDestinationDtoProperties = logStreamCrowdstrikeDestinationDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer,
        LogStreamCrowdstrikeDestinationDto value,
        JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.LogStreamCrowdstrikeDestinationDtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.LogStreamDto, options), written);
        writer.WriteEndObject();
    }
}
