using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderIntegrationDTO, GitLabCredentialProviderIntegrationDTO.
/// </summary>
[JsonConverter(typeof(GitLabCredentialProviderIntegrationDtoConverter))]
public record GitLabCredentialProviderIntegrationDto
{
    public required CredentialProviderIntegrationDto CredentialProviderIntegrationDto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required GitLabCredentialProviderIntegrationDtoProperties GitLabCredentialProviderIntegrationDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderIntegrationDto credentialProviderIntegrationDto,
        out GitLabCredentialProviderIntegrationDtoProperties gitLabCredentialProviderIntegrationDtoProperties)
    {
        credentialProviderIntegrationDto = CredentialProviderIntegrationDto;
        gitLabCredentialProviderIntegrationDtoProperties = GitLabCredentialProviderIntegrationDtoProperties;
    }

    public static implicit operator CredentialProviderIntegrationDto(GitLabCredentialProviderIntegrationDto value) =>
        value.CredentialProviderIntegrationDto;

    public static implicit operator GitLabCredentialProviderIntegrationDtoProperties(GitLabCredentialProviderIntegrationDto value) =>
        value.GitLabCredentialProviderIntegrationDtoProperties;
}

file class GitLabCredentialProviderIntegrationDtoConverter : JsonConverter<GitLabCredentialProviderIntegrationDto>
{
    public override GitLabCredentialProviderIntegrationDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderIntegrationDto = root.Deserialize<CredentialProviderIntegrationDto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderIntegrationDto");
        var gitLabCredentialProviderIntegrationDtoProperties = root.Deserialize<GitLabCredentialProviderIntegrationDtoProperties>(
            options) ??
            throw new JsonException("Failed to deserialize GitLabCredentialProviderIntegrationDtoProperties");
        return new GitLabCredentialProviderIntegrationDto
        {
            CredentialProviderIntegrationDto = credentialProviderIntegrationDto,
            GitLabCredentialProviderIntegrationDtoProperties = gitLabCredentialProviderIntegrationDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer,
        GitLabCredentialProviderIntegrationDto value,
        JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.GitLabCredentialProviderIntegrationDtoProperties, options),
            written);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CredentialProviderIntegrationDto, options),
            written);
        writer.WriteEndObject();
    }
}
