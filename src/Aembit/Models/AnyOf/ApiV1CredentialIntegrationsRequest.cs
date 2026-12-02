using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;
using Aembit.Core.Models;
using Aembit.Models.AllOf;

namespace Aembit.Models.AnyOf;

/// <summary>
/// Individual Credential Provider Integration
/// </summary>
[JsonConverter(typeof(ApiV1CredentialIntegrationsRequestConverter))]
public record ApiV1CredentialIntegrationsRequest
{
    private readonly Optional<CredentialProviderIntegrationDto> _credentialProviderIntegrationDtoValue;

    private readonly Optional<GitLabCredentialProviderIntegrationDto> _gitLabCredentialProviderIntegrationDtoValue;

    private readonly Optional<AwsIamRoleCpiDto> _awsIamRoleCpiDtoValue;

    private readonly Optional<AzureEntraFederationCredentialProviderIntegrationDto> _azureEntraFederationCredentialProviderIntegrationDtoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1CredentialIntegrationsRequest(Optional<CredentialProviderIntegrationDto> credentialProviderIntegrationDtoValue,
        Optional<GitLabCredentialProviderIntegrationDto> gitLabCredentialProviderIntegrationDtoValue,
        Optional<AwsIamRoleCpiDto> awsIamRoleCpiDtoValue,
        Optional<AzureEntraFederationCredentialProviderIntegrationDto> azureEntraFederationCredentialProviderIntegrationDtoValue,
        Optional<UnknownArm> unknownValue)
    {
        _credentialProviderIntegrationDtoValue = credentialProviderIntegrationDtoValue;
        _gitLabCredentialProviderIntegrationDtoValue = gitLabCredentialProviderIntegrationDtoValue;
        _awsIamRoleCpiDtoValue = awsIamRoleCpiDtoValue;
        _azureEntraFederationCredentialProviderIntegrationDtoValue =
            azureEntraFederationCredentialProviderIntegrationDtoValue;
        _unknownValue = unknownValue;
    }

    public static ApiV1CredentialIntegrationsRequest CredentialProviderIntegrationDto(CredentialProviderIntegrationDto value) =>
        new(Optional<CredentialProviderIntegrationDto>.Some(value), default, default, default, default);

    public static ApiV1CredentialIntegrationsRequest GitLabCredentialProviderIntegrationDto(GitLabCredentialProviderIntegrationDto value) =>
        new(default, Optional<GitLabCredentialProviderIntegrationDto>.Some(value), default, default, default);

    public static ApiV1CredentialIntegrationsRequest AwsIamRoleCpiDto(AwsIamRoleCpiDto value) =>
        new(default, default, Optional<AwsIamRoleCpiDto>.Some(value), default, default);

    public static ApiV1CredentialIntegrationsRequest AzureEntraFederationCredentialProviderIntegrationDto(AzureEntraFederationCredentialProviderIntegrationDto value) =>
        new(
            default,
            default,
            default,
            Optional<AzureEntraFederationCredentialProviderIntegrationDto>.Some(value),
            default);

    internal static ApiV1CredentialIntegrationsRequest Unknown(JsonElement value) =>
        new(default, default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetCredentialProviderIntegrationDto([NotNullWhen(true)] out CredentialProviderIntegrationDto? value) =>
        _credentialProviderIntegrationDtoValue.TryGetValue(out value);

    public bool TryGetGitLabCredentialProviderIntegrationDto([NotNullWhen(true)] out GitLabCredentialProviderIntegrationDto? value) =>
        _gitLabCredentialProviderIntegrationDtoValue.TryGetValue(out value);

    public bool TryGetAwsIamRoleCpiDto([NotNullWhen(true)] out AwsIamRoleCpiDto? value) =>
        _awsIamRoleCpiDtoValue.TryGetValue(out value);

    public bool TryGetAzureEntraFederationCredentialProviderIntegrationDto([NotNullWhen(true)] out AzureEntraFederationCredentialProviderIntegrationDto? value) =>
        _azureEntraFederationCredentialProviderIntegrationDtoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1CredentialIntegrationsRequest(CredentialProviderIntegrationDto value) =>
        CredentialProviderIntegrationDto(value);

    public static implicit operator ApiV1CredentialIntegrationsRequest(GitLabCredentialProviderIntegrationDto value) =>
        GitLabCredentialProviderIntegrationDto(value);

    public static implicit operator ApiV1CredentialIntegrationsRequest(AwsIamRoleCpiDto value) =>
        AwsIamRoleCpiDto(value);

    public static implicit operator ApiV1CredentialIntegrationsRequest(AzureEntraFederationCredentialProviderIntegrationDto value) =>
        AzureEntraFederationCredentialProviderIntegrationDto(value);

    public TResult Match<TResult>(Func<CredentialProviderIntegrationDto, TResult> onCredentialProviderIntegrationDto,
        Func<GitLabCredentialProviderIntegrationDto, TResult> onGitLabCredentialProviderIntegrationDto,
        Func<AwsIamRoleCpiDto, TResult> onAwsIamRoleCpiDto,
        Func<AzureEntraFederationCredentialProviderIntegrationDto, TResult> onAzureEntraFederationCredentialProviderIntegrationDto,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCredentialProviderIntegrationDto(
                out var credentialProviderIntegrationDtoValue) => onCredentialProviderIntegrationDto(
                credentialProviderIntegrationDtoValue),
            _ when TryGetGitLabCredentialProviderIntegrationDto(
                out var gitLabCredentialProviderIntegrationDtoValue) => onGitLabCredentialProviderIntegrationDto(
                gitLabCredentialProviderIntegrationDtoValue),
            _ when TryGetAwsIamRoleCpiDto(out var awsIamRoleCpiDtoValue) => onAwsIamRoleCpiDto(awsIamRoleCpiDtoValue),
            _ when TryGetAzureEntraFederationCredentialProviderIntegrationDto(
                out var azureEntraFederationCredentialProviderIntegrationDtoValue) => onAzureEntraFederationCredentialProviderIntegrationDto(
                azureEntraFederationCredentialProviderIntegrationDtoValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV1CredentialIntegrationsRequest)} holds no value.")
        };

    public void Match(Action<CredentialProviderIntegrationDto> onCredentialProviderIntegrationDto,
        Action<GitLabCredentialProviderIntegrationDto> onGitLabCredentialProviderIntegrationDto,
        Action<AwsIamRoleCpiDto> onAwsIamRoleCpiDto,
        Action<AzureEntraFederationCredentialProviderIntegrationDto> onAzureEntraFederationCredentialProviderIntegrationDto,
        Action<JsonElement> otherwise)
    {
        if (TryGetCredentialProviderIntegrationDto(
            out var credentialProviderIntegrationDtoValue)) onCredentialProviderIntegrationDto(
            credentialProviderIntegrationDtoValue);
        else if (TryGetGitLabCredentialProviderIntegrationDto(
            out var gitLabCredentialProviderIntegrationDtoValue)) onGitLabCredentialProviderIntegrationDto(
            gitLabCredentialProviderIntegrationDtoValue);
        else if (TryGetAwsIamRoleCpiDto(out var awsIamRoleCpiDtoValue)) onAwsIamRoleCpiDto(awsIamRoleCpiDtoValue);
        else if (TryGetAzureEntraFederationCredentialProviderIntegrationDto(
            out var azureEntraFederationCredentialProviderIntegrationDtoValue)) onAzureEntraFederationCredentialProviderIntegrationDto(
            azureEntraFederationCredentialProviderIntegrationDtoValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV1CredentialIntegrationsRequest)} holds no value.");
    }
}

file sealed class ApiV1CredentialIntegrationsRequestConverter : JsonConverter<ApiV1CredentialIntegrationsRequest>
{
    public override ApiV1CredentialIntegrationsRequest Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<CredentialProviderIntegrationDto>(
            root,
            options,
            out var credentialProviderIntegrationDtoValue))
        {
            return ApiV1CredentialIntegrationsRequest.CredentialProviderIntegrationDto(
                credentialProviderIntegrationDtoValue);
        }
        if (JsonSerializer.TryDeserialize<GitLabCredentialProviderIntegrationDto>(
            root,
            options,
            out var gitLabCredentialProviderIntegrationDtoValue))
        {
            return ApiV1CredentialIntegrationsRequest.GitLabCredentialProviderIntegrationDto(
                gitLabCredentialProviderIntegrationDtoValue);
        }
        if (JsonSerializer.TryDeserialize<AwsIamRoleCpiDto>(root, options, out var awsIamRoleCpiDtoValue))
        {
            return ApiV1CredentialIntegrationsRequest.AwsIamRoleCpiDto(awsIamRoleCpiDtoValue);
        }
        if (JsonSerializer.TryDeserialize<AzureEntraFederationCredentialProviderIntegrationDto>(
            root,
            options,
            out var azureEntraFederationCredentialProviderIntegrationDtoValue))
        {
            return ApiV1CredentialIntegrationsRequest.AzureEntraFederationCredentialProviderIntegrationDto(
                azureEntraFederationCredentialProviderIntegrationDtoValue);
        }
        return ApiV1CredentialIntegrationsRequest.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ApiV1CredentialIntegrationsRequest value,
        JsonSerializerOptions options)
    {
        if (value.TryGetCredentialProviderIntegrationDto(out var credentialProviderIntegrationDtoValue))
        {
            JsonSerializer.Serialize(writer, credentialProviderIntegrationDtoValue, options);
        }
        else if (value.TryGetGitLabCredentialProviderIntegrationDto(
            out var gitLabCredentialProviderIntegrationDtoValue))
        {
            JsonSerializer.Serialize(writer, gitLabCredentialProviderIntegrationDtoValue, options);
        }
        else if (value.TryGetAwsIamRoleCpiDto(out var awsIamRoleCpiDtoValue))
        {
            JsonSerializer.Serialize(writer, awsIamRoleCpiDtoValue, options);
        }
        else if (value.TryGetAzureEntraFederationCredentialProviderIntegrationDto(
            out var azureEntraFederationCredentialProviderIntegrationDtoValue))
        {
            JsonSerializer.Serialize(writer, azureEntraFederationCredentialProviderIntegrationDtoValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(ApiV1CredentialIntegrationsRequest)} contains no valid value to serialize.");
        }
    }
}
