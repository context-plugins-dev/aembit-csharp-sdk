using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models.AllOf;

/// <summary>
/// All Of CredentialProviderV2DTO, CPGitLabManagedAccountDTO.
/// </summary>
[JsonConverter(typeof(CpGitLabManagedAccountDtoConverter))]
public record CpGitLabManagedAccountDto
{
    public required CredentialProviderV2Dto CredentialProviderV2Dto
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CpGitLabManagedAccountDtoProperties CpGitLabManagedAccountDtoProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public void Deconstruct(out CredentialProviderV2Dto credentialProviderV2Dto,
        out CpGitLabManagedAccountDtoProperties cpGitLabManagedAccountDtoProperties)
    {
        credentialProviderV2Dto = CredentialProviderV2Dto;
        cpGitLabManagedAccountDtoProperties = CpGitLabManagedAccountDtoProperties;
    }

    public static implicit operator CredentialProviderV2Dto(CpGitLabManagedAccountDto value) =>
        value.CredentialProviderV2Dto;

    public static implicit operator CpGitLabManagedAccountDtoProperties(CpGitLabManagedAccountDto value) =>
        value.CpGitLabManagedAccountDtoProperties;
}

file class CpGitLabManagedAccountDtoConverter : JsonConverter<CpGitLabManagedAccountDto>
{
    public override CpGitLabManagedAccountDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var credentialProviderV2Dto = root.Deserialize<CredentialProviderV2Dto>(options) ??
            throw new JsonException("Failed to deserialize CredentialProviderV2Dto");
        var cpGitLabManagedAccountDtoProperties = root.Deserialize<CpGitLabManagedAccountDtoProperties>(options) ??
            throw new JsonException("Failed to deserialize CpGitLabManagedAccountDtoProperties");
        return new CpGitLabManagedAccountDto
        {
            CredentialProviderV2Dto = credentialProviderV2Dto,
            CpGitLabManagedAccountDtoProperties = cpGitLabManagedAccountDtoProperties,
        };
    }

    public override void Write(Utf8JsonWriter writer, CpGitLabManagedAccountDto value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CpGitLabManagedAccountDtoProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CredentialProviderV2Dto, options), written);
        writer.WriteEndObject();
    }
}
