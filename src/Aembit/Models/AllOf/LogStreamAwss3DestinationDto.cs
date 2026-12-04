using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of LogStreamDTO, LogStreamAWSS3DestinationDTO.
/// </summary>
[JsonConverter(typeof(LogStreamAwss3DestinationDtoConverter))]
public record LogStreamAwss3DestinationDto
{
    public required LogStreamDto LogStreamDto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required LogStreamAwss3DestinationDtoProperties LogStreamAwss3DestinationDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out LogStreamDto logStreamDto,
        out LogStreamAwss3DestinationDtoProperties logStreamAwss3DestinationDtoProperties)
    {
        logStreamDto = LogStreamDto;
        logStreamAwss3DestinationDtoProperties = LogStreamAwss3DestinationDtoProperties;
    }

    public static implicit operator LogStreamDto(LogStreamAwss3DestinationDto value) => value.LogStreamDto;

    public static implicit operator LogStreamAwss3DestinationDtoProperties(LogStreamAwss3DestinationDto value) =>
        value.LogStreamAwss3DestinationDtoProperties;
}

file class LogStreamAwss3DestinationDtoConverter : JsonConverter<LogStreamAwss3DestinationDto>
{
    public override LogStreamAwss3DestinationDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var logStreamDto = root.Deserialize<LogStreamDto>(options) ??
            throw new JsonException("Failed to deserialize LogStreamDto");
        var logStreamAwss3DestinationDtoProperties = root.Deserialize<LogStreamAwss3DestinationDtoProperties>(
            options) ??
            throw new JsonException("Failed to deserialize LogStreamAwss3DestinationDtoProperties");
        return new LogStreamAwss3DestinationDto
        {
            LogStreamDto = logStreamDto,
            LogStreamAwss3DestinationDtoProperties = logStreamAwss3DestinationDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, LogStreamAwss3DestinationDto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.LogStreamAwss3DestinationDtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.LogStreamDto, options), written);
        writer.WriteEndObject();
    }
}
