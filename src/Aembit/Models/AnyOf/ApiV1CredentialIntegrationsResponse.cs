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
[JsonConverter(typeof(ApiV1CredentialIntegrationsResponseConverter))]
public record ApiV1CredentialIntegrationsResponse
{
    private readonly Optional<AzureEntraFederationCredentialProviderIntegrationDto> _azureEntraFederationCredentialProviderIntegrationDtoValue;

    private readonly Optional<GitLabCredentialProviderIntegrationDto> _gitLabCredentialProviderIntegrationDtoValue;

    private readonly Optional<AwsIamRoleCpiDto> _awsIamRoleCpiDtoValue;

    private readonly Optional<CredentialProviderIntegrationDto> _credentialProviderIntegrationDtoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1CredentialIntegrationsResponse(Optional<AzureEntraFederationCredentialProviderIntegrationDto> azureEntraFederationCredentialProviderIntegrationDtoValue,
        Optional<GitLabCredentialProviderIntegrationDto> gitLabCredentialProviderIntegrationDtoValue,
        Optional<AwsIamRoleCpiDto> awsIamRoleCpiDtoValue,
        Optional<CredentialProviderIntegrationDto> credentialProviderIntegrationDtoValue,
        Optional<UnknownArm> unknownValue)
    {
        _azureEntraFederationCredentialProviderIntegrationDtoValue =
            azureEntraFederationCredentialProviderIntegrationDtoValue;
        _gitLabCredentialProviderIntegrationDtoValue = gitLabCredentialProviderIntegrationDtoValue;
        _awsIamRoleCpiDtoValue = awsIamRoleCpiDtoValue;
        _credentialProviderIntegrationDtoValue = credentialProviderIntegrationDtoValue;
        _unknownValue = unknownValue;
    }

    public static ApiV1CredentialIntegrationsResponse AzureEntraFederationCredentialProviderIntegrationDto(AzureEntraFederationCredentialProviderIntegrationDto value) =>
        new(
            Optional<AzureEntraFederationCredentialProviderIntegrationDto>.Some(value),
            default,
            default,
            default,
            default);

    public static ApiV1CredentialIntegrationsResponse GitLabCredentialProviderIntegrationDto(GitLabCredentialProviderIntegrationDto value) =>
        new(default, Optional<GitLabCredentialProviderIntegrationDto>.Some(value), default, default, default);

    public static ApiV1CredentialIntegrationsResponse AwsIamRoleCpiDto(AwsIamRoleCpiDto value) =>
        new(default, default, Optional<AwsIamRoleCpiDto>.Some(value), default, default);

    public static ApiV1CredentialIntegrationsResponse CredentialProviderIntegrationDto(CredentialProviderIntegrationDto value) =>
        new(default, default, default, Optional<CredentialProviderIntegrationDto>.Some(value), default);

    internal static ApiV1CredentialIntegrationsResponse Unknown(JsonElement value) =>
        new(default, default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetAzureEntraFederationCredentialProviderIntegrationDto([NotNullWhen(true)] out AzureEntraFederationCredentialProviderIntegrationDto? value) =>
        _azureEntraFederationCredentialProviderIntegrationDtoValue.TryGetValue(out value);

    public bool TryGetGitLabCredentialProviderIntegrationDto([NotNullWhen(true)] out GitLabCredentialProviderIntegrationDto? value) =>
        _gitLabCredentialProviderIntegrationDtoValue.TryGetValue(out value);

    public bool TryGetAwsIamRoleCpiDto([NotNullWhen(true)] out AwsIamRoleCpiDto? value) =>
        _awsIamRoleCpiDtoValue.TryGetValue(out value);

    public bool TryGetCredentialProviderIntegrationDto([NotNullWhen(true)] out CredentialProviderIntegrationDto? value) =>
        _credentialProviderIntegrationDtoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1CredentialIntegrationsResponse(AzureEntraFederationCredentialProviderIntegrationDto value) =>
        AzureEntraFederationCredentialProviderIntegrationDto(value);

    public static implicit operator ApiV1CredentialIntegrationsResponse(GitLabCredentialProviderIntegrationDto value) =>
        GitLabCredentialProviderIntegrationDto(value);

    public static implicit operator ApiV1CredentialIntegrationsResponse(AwsIamRoleCpiDto value) =>
        AwsIamRoleCpiDto(value);

    public static implicit operator ApiV1CredentialIntegrationsResponse(CredentialProviderIntegrationDto value) =>
        CredentialProviderIntegrationDto(value);

    public TResult Match<TResult>(Func<AzureEntraFederationCredentialProviderIntegrationDto, TResult> onAzureEntraFederationCredentialProviderIntegrationDto,
        Func<GitLabCredentialProviderIntegrationDto, TResult> onGitLabCredentialProviderIntegrationDto,
        Func<AwsIamRoleCpiDto, TResult> onAwsIamRoleCpiDto,
        Func<CredentialProviderIntegrationDto, TResult> onCredentialProviderIntegrationDto,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAzureEntraFederationCredentialProviderIntegrationDto(
                out var azureEntraFederationCredentialProviderIntegrationDtoValue) => onAzureEntraFederationCredentialProviderIntegrationDto(
                azureEntraFederationCredentialProviderIntegrationDtoValue),
            _ when TryGetGitLabCredentialProviderIntegrationDto(
                out var gitLabCredentialProviderIntegrationDtoValue) => onGitLabCredentialProviderIntegrationDto(
                gitLabCredentialProviderIntegrationDtoValue),
            _ when TryGetAwsIamRoleCpiDto(out var awsIamRoleCpiDtoValue) => onAwsIamRoleCpiDto(awsIamRoleCpiDtoValue),
            _ when TryGetCredentialProviderIntegrationDto(
                out var credentialProviderIntegrationDtoValue) => onCredentialProviderIntegrationDto(
                credentialProviderIntegrationDtoValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV1CredentialIntegrationsResponse)} holds no value.")
        };

    public void Match(Action<AzureEntraFederationCredentialProviderIntegrationDto> onAzureEntraFederationCredentialProviderIntegrationDto,
        Action<GitLabCredentialProviderIntegrationDto> onGitLabCredentialProviderIntegrationDto,
        Action<AwsIamRoleCpiDto> onAwsIamRoleCpiDto,
        Action<CredentialProviderIntegrationDto> onCredentialProviderIntegrationDto,
        Action<JsonElement> otherwise)
    {
        if (TryGetAzureEntraFederationCredentialProviderIntegrationDto(
            out var azureEntraFederationCredentialProviderIntegrationDtoValue)) onAzureEntraFederationCredentialProviderIntegrationDto(
            azureEntraFederationCredentialProviderIntegrationDtoValue);
        else if (TryGetGitLabCredentialProviderIntegrationDto(
            out var gitLabCredentialProviderIntegrationDtoValue)) onGitLabCredentialProviderIntegrationDto(
            gitLabCredentialProviderIntegrationDtoValue);
        else if (TryGetAwsIamRoleCpiDto(out var awsIamRoleCpiDtoValue)) onAwsIamRoleCpiDto(awsIamRoleCpiDtoValue);
        else if (TryGetCredentialProviderIntegrationDto(
            out var credentialProviderIntegrationDtoValue)) onCredentialProviderIntegrationDto(
            credentialProviderIntegrationDtoValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV1CredentialIntegrationsResponse)} holds no value.");
    }

    public virtual bool Equals(ApiV1CredentialIntegrationsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetAzureEntraFederationCredentialProviderIntegrationDto(
                out var value) => other.TryGetAzureEntraFederationCredentialProviderIntegrationDto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGitLabCredentialProviderIntegrationDto(
                out var value) => other.TryGetGitLabCredentialProviderIntegrationDto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAwsIamRoleCpiDto(out var value) => other.TryGetAwsIamRoleCpiDto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCredentialProviderIntegrationDto(
                out var value) => other.TryGetCredentialProviderIntegrationDto(out var otherValue)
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

        if (TryGetAzureEntraFederationCredentialProviderIntegrationDto(
            out var azureEntraFederationCredentialProviderIntegrationDtoValue))
        {
            hash.Add(0);
            hash.AddValue(azureEntraFederationCredentialProviderIntegrationDtoValue);
        }
        else if (TryGetGitLabCredentialProviderIntegrationDto(out var gitLabCredentialProviderIntegrationDtoValue))
        {
            hash.Add(1);
            hash.AddValue(gitLabCredentialProviderIntegrationDtoValue);
        }
        else if (TryGetAwsIamRoleCpiDto(out var awsIamRoleCpiDtoValue))
        {
            hash.Add(2);
            hash.AddValue(awsIamRoleCpiDtoValue);
        }
        else if (TryGetCredentialProviderIntegrationDto(out var credentialProviderIntegrationDtoValue))
        {
            hash.Add(3);
            hash.AddValue(credentialProviderIntegrationDtoValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(4);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ApiV1CredentialIntegrationsResponseConverter : JsonConverter<ApiV1CredentialIntegrationsResponse>
{
    public override ApiV1CredentialIntegrationsResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<AzureEntraFederationCredentialProviderIntegrationDto>(
            root,
            options,
            out var azureEntraFederationCredentialProviderIntegrationDtoValue))
        {
            return ApiV1CredentialIntegrationsResponse.AzureEntraFederationCredentialProviderIntegrationDto(
                azureEntraFederationCredentialProviderIntegrationDtoValue);
        }
        if (JsonSerializer.TryDeserialize<GitLabCredentialProviderIntegrationDto>(
            root,
            options,
            out var gitLabCredentialProviderIntegrationDtoValue))
        {
            return ApiV1CredentialIntegrationsResponse.GitLabCredentialProviderIntegrationDto(
                gitLabCredentialProviderIntegrationDtoValue);
        }
        if (JsonSerializer.TryDeserialize<AwsIamRoleCpiDto>(root, options, out var awsIamRoleCpiDtoValue))
        {
            return ApiV1CredentialIntegrationsResponse.AwsIamRoleCpiDto(awsIamRoleCpiDtoValue);
        }
        if (JsonSerializer.TryDeserialize<CredentialProviderIntegrationDto>(
            root,
            options,
            out var credentialProviderIntegrationDtoValue))
        {
            return ApiV1CredentialIntegrationsResponse.CredentialProviderIntegrationDto(
                credentialProviderIntegrationDtoValue);
        }
        return ApiV1CredentialIntegrationsResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ApiV1CredentialIntegrationsResponse value,
        JsonSerializerOptions options)
    {
        if (value.TryGetAzureEntraFederationCredentialProviderIntegrationDto(
            out var azureEntraFederationCredentialProviderIntegrationDtoValue))
        {
            JsonSerializer.Serialize(writer, azureEntraFederationCredentialProviderIntegrationDtoValue, options);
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
        else if (value.TryGetCredentialProviderIntegrationDto(out var credentialProviderIntegrationDtoValue))
        {
            JsonSerializer.Serialize(writer, credentialProviderIntegrationDtoValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(ApiV1CredentialIntegrationsResponse)} contains no valid value to serialize.");
        }
    }
}
