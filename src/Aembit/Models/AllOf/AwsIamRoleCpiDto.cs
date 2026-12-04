using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderIntegrationDTO, AwsIamRoleCpiDTO.
/// </summary>
[JsonConverter(typeof(AwsIamRoleCpiDtoConverter))]
public record AwsIamRoleCpiDto
{
    public required CredentialProviderIntegrationDto CredentialProviderIntegrationDto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required AwsIamRoleCpiDtoProperties AwsIamRoleCpiDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderIntegrationDto credentialProviderIntegrationDto,
        out AwsIamRoleCpiDtoProperties awsIamRoleCpiDtoProperties)
    {
        credentialProviderIntegrationDto = CredentialProviderIntegrationDto;
        awsIamRoleCpiDtoProperties = AwsIamRoleCpiDtoProperties;
    }

    public static implicit operator CredentialProviderIntegrationDto(AwsIamRoleCpiDto value) =>
        value.CredentialProviderIntegrationDto;

    public static implicit operator AwsIamRoleCpiDtoProperties(AwsIamRoleCpiDto value) =>
        value.AwsIamRoleCpiDtoProperties;
}

file class AwsIamRoleCpiDtoConverter : JsonConverter<AwsIamRoleCpiDto>
{
    public override AwsIamRoleCpiDto Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderIntegrationDto = root.Deserialize<CredentialProviderIntegrationDto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderIntegrationDto");
        var awsIamRoleCpiDtoProperties = root.Deserialize<AwsIamRoleCpiDtoProperties>(options) ??
            throw new JsonException("Failed to deserialize AwsIamRoleCpiDtoProperties");
        return new AwsIamRoleCpiDto
        {
            CredentialProviderIntegrationDto = credentialProviderIntegrationDto,
            AwsIamRoleCpiDtoProperties = awsIamRoleCpiDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, AwsIamRoleCpiDto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.AwsIamRoleCpiDtoProperties, options), written);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CredentialProviderIntegrationDto, options),
            written);
        writer.WriteEndObject();
    }
}
