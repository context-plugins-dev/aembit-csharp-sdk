using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderIntegrationDTO, AzureEntraFederationCredentialProviderIntegrationDTO.
/// </summary>
[JsonConverter(typeof(AzureEntraFederationCredentialProviderIntegrationDtoConverter))]
public record AzureEntraFederationCredentialProviderIntegrationDto
{
    public required CredentialProviderIntegrationDto CredentialProviderIntegrationDto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required AzureEntraFederationCredentialProviderIntegrationDtoProperties AzureEntraFederationCredentialProviderIntegrationDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderIntegrationDto credentialProviderIntegrationDto,
        out AzureEntraFederationCredentialProviderIntegrationDtoProperties azureEntraFederationCredentialProviderIntegrationDtoProperties)
    {
        credentialProviderIntegrationDto = CredentialProviderIntegrationDto;
        azureEntraFederationCredentialProviderIntegrationDtoProperties =
            AzureEntraFederationCredentialProviderIntegrationDtoProperties;
    }

    public static implicit operator CredentialProviderIntegrationDto(AzureEntraFederationCredentialProviderIntegrationDto value) =>
        value.CredentialProviderIntegrationDto;

    public static implicit operator AzureEntraFederationCredentialProviderIntegrationDtoProperties(AzureEntraFederationCredentialProviderIntegrationDto value) =>
        value.AzureEntraFederationCredentialProviderIntegrationDtoProperties;
}

file class AzureEntraFederationCredentialProviderIntegrationDtoConverter : JsonConverter<AzureEntraFederationCredentialProviderIntegrationDto>
{
    public override AzureEntraFederationCredentialProviderIntegrationDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderIntegrationDto = root.Deserialize<CredentialProviderIntegrationDto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderIntegrationDto");
        var azureEntraFederationCredentialProviderIntegrationDtoProperties = root.Deserialize<AzureEntraFederationCredentialProviderIntegrationDtoProperties>(
            options) ??
            throw new JsonException(
                "Failed to deserialize AzureEntraFederationCredentialProviderIntegrationDtoProperties");
        return new AzureEntraFederationCredentialProviderIntegrationDto
        {
            CredentialProviderIntegrationDto = credentialProviderIntegrationDto,
            AzureEntraFederationCredentialProviderIntegrationDtoProperties = azureEntraFederationCredentialProviderIntegrationDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer,
        AzureEntraFederationCredentialProviderIntegrationDto value,
        JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(
                value.AzureEntraFederationCredentialProviderIntegrationDtoProperties,
                options),
            written);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CredentialProviderIntegrationDto, options),
            written);
        writer.WriteEndObject();
    }
}
