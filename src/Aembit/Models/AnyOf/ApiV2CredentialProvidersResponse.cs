using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;
using Aembit.Core.Models;
using Aembit.Models.AllOf;

namespace Aembit.Models.AnyOf;

[JsonConverter(typeof(ApiV2CredentialProvidersResponseConverter))]
public record ApiV2CredentialProvidersResponse
{
    private readonly Optional<CpTypeVaultClientTokenV2Dto> _cpTypeVaultClientTokenV2DtoValue;

    private readonly Optional<CpTypeAzureEntraFederationV2Dto> _cpTypeAzureEntraFederationV2DtoValue;

    private readonly Optional<CpTypeJwtTokenV2Dto> _cpTypeJwtTokenV2DtoValue;

    private readonly Optional<CpTypeClaudeWifV2Dto> _cpTypeClaudeWifV2DtoValue;

    private readonly Optional<CpTypeOAuth2AuthorizationCodeUiv2Dto> _cpTypeOAuth2AuthorizationCodeUiv2DtoValue;

    private readonly Optional<CpTypeAembitAccessTokenV2Dto> _cpTypeAembitAccessTokenV2DtoValue;

    private readonly Optional<CpGitLabManagedAccountDto> _cpGitLabManagedAccountDtoValue;

    private readonly Optional<CpTypeGoogleWorkflowIdFederationV2Dto> _cpTypeGoogleWorkflowIdFederationV2DtoValue;

    private readonly Optional<CpTypeOAuth2ClientCredentialsUiv2Dto> _cpTypeOAuth2ClientCredentialsUiv2DtoValue;

    private readonly Optional<CpTypeOpenAiWifV2Dto> _cpTypeOpenAiWifV2DtoValue;

    private readonly Optional<CpTypeUsernamePasswordUiv2Dto> _cpTypeUsernamePasswordUiv2DtoValue;

    private readonly Optional<CpTypeApiKeyUiv2Dto> _cpTypeApiKeyUiv2DtoValue;

    private readonly Optional<CpAwsStsV2Dto> _cpAwsStsV2DtoValue;

    private readonly Optional<CpTypeAzureKeyVaultValueDto> _cpTypeAzureKeyVaultValueDtoValue;

    private readonly Optional<CredentialProviderV2Dto> _credentialProviderV2DtoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV2CredentialProvidersResponse(Optional<CpTypeVaultClientTokenV2Dto> cpTypeVaultClientTokenV2DtoValue,
        Optional<CpTypeAzureEntraFederationV2Dto> cpTypeAzureEntraFederationV2DtoValue,
        Optional<CpTypeJwtTokenV2Dto> cpTypeJwtTokenV2DtoValue,
        Optional<CpTypeClaudeWifV2Dto> cpTypeClaudeWifV2DtoValue,
        Optional<CpTypeOAuth2AuthorizationCodeUiv2Dto> cpTypeOAuth2AuthorizationCodeUiv2DtoValue,
        Optional<CpTypeAembitAccessTokenV2Dto> cpTypeAembitAccessTokenV2DtoValue,
        Optional<CpGitLabManagedAccountDto> cpGitLabManagedAccountDtoValue,
        Optional<CpTypeGoogleWorkflowIdFederationV2Dto> cpTypeGoogleWorkflowIdFederationV2DtoValue,
        Optional<CpTypeOAuth2ClientCredentialsUiv2Dto> cpTypeOAuth2ClientCredentialsUiv2DtoValue,
        Optional<CpTypeOpenAiWifV2Dto> cpTypeOpenAiWifV2DtoValue,
        Optional<CpTypeUsernamePasswordUiv2Dto> cpTypeUsernamePasswordUiv2DtoValue,
        Optional<CpTypeApiKeyUiv2Dto> cpTypeApiKeyUiv2DtoValue,
        Optional<CpAwsStsV2Dto> cpAwsStsV2DtoValue,
        Optional<CpTypeAzureKeyVaultValueDto> cpTypeAzureKeyVaultValueDtoValue,
        Optional<CredentialProviderV2Dto> credentialProviderV2DtoValue,
        Optional<UnknownArm> unknownValue)
    {
        _cpTypeVaultClientTokenV2DtoValue = cpTypeVaultClientTokenV2DtoValue;
        _cpTypeAzureEntraFederationV2DtoValue = cpTypeAzureEntraFederationV2DtoValue;
        _cpTypeJwtTokenV2DtoValue = cpTypeJwtTokenV2DtoValue;
        _cpTypeClaudeWifV2DtoValue = cpTypeClaudeWifV2DtoValue;
        _cpTypeOAuth2AuthorizationCodeUiv2DtoValue = cpTypeOAuth2AuthorizationCodeUiv2DtoValue;
        _cpTypeAembitAccessTokenV2DtoValue = cpTypeAembitAccessTokenV2DtoValue;
        _cpGitLabManagedAccountDtoValue = cpGitLabManagedAccountDtoValue;
        _cpTypeGoogleWorkflowIdFederationV2DtoValue = cpTypeGoogleWorkflowIdFederationV2DtoValue;
        _cpTypeOAuth2ClientCredentialsUiv2DtoValue = cpTypeOAuth2ClientCredentialsUiv2DtoValue;
        _cpTypeOpenAiWifV2DtoValue = cpTypeOpenAiWifV2DtoValue;
        _cpTypeUsernamePasswordUiv2DtoValue = cpTypeUsernamePasswordUiv2DtoValue;
        _cpTypeApiKeyUiv2DtoValue = cpTypeApiKeyUiv2DtoValue;
        _cpAwsStsV2DtoValue = cpAwsStsV2DtoValue;
        _cpTypeAzureKeyVaultValueDtoValue = cpTypeAzureKeyVaultValueDtoValue;
        _credentialProviderV2DtoValue = credentialProviderV2DtoValue;
        _unknownValue = unknownValue;
    }

    public static ApiV2CredentialProvidersResponse CpTypeVaultClientTokenV2Dto(CpTypeVaultClientTokenV2Dto value) =>
        new(
            Optional<CpTypeVaultClientTokenV2Dto>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ApiV2CredentialProvidersResponse CpTypeAzureEntraFederationV2Dto(CpTypeAzureEntraFederationV2Dto value) =>
        new(
            default,
            Optional<CpTypeAzureEntraFederationV2Dto>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ApiV2CredentialProvidersResponse CpTypeJwtTokenV2Dto(CpTypeJwtTokenV2Dto value) =>
        new(
            default,
            default,
            Optional<CpTypeJwtTokenV2Dto>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ApiV2CredentialProvidersResponse CpTypeClaudeWifV2Dto(CpTypeClaudeWifV2Dto value) =>
        new(
            default,
            default,
            default,
            Optional<CpTypeClaudeWifV2Dto>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ApiV2CredentialProvidersResponse CpTypeOAuth2AuthorizationCodeUiv2Dto(CpTypeOAuth2AuthorizationCodeUiv2Dto value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<CpTypeOAuth2AuthorizationCodeUiv2Dto>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ApiV2CredentialProvidersResponse CpTypeAembitAccessTokenV2Dto(CpTypeAembitAccessTokenV2Dto value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<CpTypeAembitAccessTokenV2Dto>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ApiV2CredentialProvidersResponse CpGitLabManagedAccountDto(CpGitLabManagedAccountDto value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CpGitLabManagedAccountDto>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ApiV2CredentialProvidersResponse CpTypeGoogleWorkflowIdFederationV2Dto(CpTypeGoogleWorkflowIdFederationV2Dto value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CpTypeGoogleWorkflowIdFederationV2Dto>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ApiV2CredentialProvidersResponse CpTypeOAuth2ClientCredentialsUiv2Dto(CpTypeOAuth2ClientCredentialsUiv2Dto value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CpTypeOAuth2ClientCredentialsUiv2Dto>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ApiV2CredentialProvidersResponse CpTypeOpenAiWifV2Dto(CpTypeOpenAiWifV2Dto value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CpTypeOpenAiWifV2Dto>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    public static ApiV2CredentialProvidersResponse CpTypeUsernamePasswordUiv2Dto(CpTypeUsernamePasswordUiv2Dto value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CpTypeUsernamePasswordUiv2Dto>.Some(value),
            default,
            default,
            default,
            default,
            default);

    public static ApiV2CredentialProvidersResponse CpTypeApiKeyUiv2Dto(CpTypeApiKeyUiv2Dto value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CpTypeApiKeyUiv2Dto>.Some(value),
            default,
            default,
            default,
            default);

    public static ApiV2CredentialProvidersResponse CpAwsStsV2Dto(CpAwsStsV2Dto value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CpAwsStsV2Dto>.Some(value),
            default,
            default,
            default);

    public static ApiV2CredentialProvidersResponse CpTypeAzureKeyVaultValueDto(CpTypeAzureKeyVaultValueDto value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CpTypeAzureKeyVaultValueDto>.Some(value),
            default,
            default);

    public static ApiV2CredentialProvidersResponse CredentialProviderV2Dto(CredentialProviderV2Dto value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CredentialProviderV2Dto>.Some(value),
            default);

    internal static ApiV2CredentialProvidersResponse Unknown(JsonElement value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetCpTypeVaultClientTokenV2Dto([NotNullWhen(true)] out CpTypeVaultClientTokenV2Dto? value) =>
        _cpTypeVaultClientTokenV2DtoValue.TryGetValue(out value);

    public bool TryGetCpTypeAzureEntraFederationV2Dto([NotNullWhen(true)] out CpTypeAzureEntraFederationV2Dto? value) =>
        _cpTypeAzureEntraFederationV2DtoValue.TryGetValue(out value);

    public bool TryGetCpTypeJwtTokenV2Dto([NotNullWhen(true)] out CpTypeJwtTokenV2Dto? value) =>
        _cpTypeJwtTokenV2DtoValue.TryGetValue(out value);

    public bool TryGetCpTypeClaudeWifV2Dto([NotNullWhen(true)] out CpTypeClaudeWifV2Dto? value) =>
        _cpTypeClaudeWifV2DtoValue.TryGetValue(out value);

    public bool TryGetCpTypeOAuth2AuthorizationCodeUiv2Dto([NotNullWhen(true)] out CpTypeOAuth2AuthorizationCodeUiv2Dto? value) =>
        _cpTypeOAuth2AuthorizationCodeUiv2DtoValue.TryGetValue(out value);

    public bool TryGetCpTypeAembitAccessTokenV2Dto([NotNullWhen(true)] out CpTypeAembitAccessTokenV2Dto? value) =>
        _cpTypeAembitAccessTokenV2DtoValue.TryGetValue(out value);

    public bool TryGetCpGitLabManagedAccountDto([NotNullWhen(true)] out CpGitLabManagedAccountDto? value) =>
        _cpGitLabManagedAccountDtoValue.TryGetValue(out value);

    public bool TryGetCpTypeGoogleWorkflowIdFederationV2Dto([NotNullWhen(true)] out CpTypeGoogleWorkflowIdFederationV2Dto? value) =>
        _cpTypeGoogleWorkflowIdFederationV2DtoValue.TryGetValue(out value);

    public bool TryGetCpTypeOAuth2ClientCredentialsUiv2Dto([NotNullWhen(true)] out CpTypeOAuth2ClientCredentialsUiv2Dto? value) =>
        _cpTypeOAuth2ClientCredentialsUiv2DtoValue.TryGetValue(out value);

    public bool TryGetCpTypeOpenAiWifV2Dto([NotNullWhen(true)] out CpTypeOpenAiWifV2Dto? value) =>
        _cpTypeOpenAiWifV2DtoValue.TryGetValue(out value);

    public bool TryGetCpTypeUsernamePasswordUiv2Dto([NotNullWhen(true)] out CpTypeUsernamePasswordUiv2Dto? value) =>
        _cpTypeUsernamePasswordUiv2DtoValue.TryGetValue(out value);

    public bool TryGetCpTypeApiKeyUiv2Dto([NotNullWhen(true)] out CpTypeApiKeyUiv2Dto? value) =>
        _cpTypeApiKeyUiv2DtoValue.TryGetValue(out value);

    public bool TryGetCpAwsStsV2Dto([NotNullWhen(true)] out CpAwsStsV2Dto? value) =>
        _cpAwsStsV2DtoValue.TryGetValue(out value);

    public bool TryGetCpTypeAzureKeyVaultValueDto([NotNullWhen(true)] out CpTypeAzureKeyVaultValueDto? value) =>
        _cpTypeAzureKeyVaultValueDtoValue.TryGetValue(out value);

    public bool TryGetCredentialProviderV2Dto([NotNullWhen(true)] out CredentialProviderV2Dto? value) =>
        _credentialProviderV2DtoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV2CredentialProvidersResponse(CpTypeVaultClientTokenV2Dto value) =>
        CpTypeVaultClientTokenV2Dto(value);

    public static implicit operator ApiV2CredentialProvidersResponse(CpTypeAzureEntraFederationV2Dto value) =>
        CpTypeAzureEntraFederationV2Dto(value);

    public static implicit operator ApiV2CredentialProvidersResponse(CpTypeJwtTokenV2Dto value) =>
        CpTypeJwtTokenV2Dto(value);

    public static implicit operator ApiV2CredentialProvidersResponse(CpTypeClaudeWifV2Dto value) =>
        CpTypeClaudeWifV2Dto(value);

    public static implicit operator ApiV2CredentialProvidersResponse(CpTypeOAuth2AuthorizationCodeUiv2Dto value) =>
        CpTypeOAuth2AuthorizationCodeUiv2Dto(value);

    public static implicit operator ApiV2CredentialProvidersResponse(CpTypeAembitAccessTokenV2Dto value) =>
        CpTypeAembitAccessTokenV2Dto(value);

    public static implicit operator ApiV2CredentialProvidersResponse(CpGitLabManagedAccountDto value) =>
        CpGitLabManagedAccountDto(value);

    public static implicit operator ApiV2CredentialProvidersResponse(CpTypeGoogleWorkflowIdFederationV2Dto value) =>
        CpTypeGoogleWorkflowIdFederationV2Dto(value);

    public static implicit operator ApiV2CredentialProvidersResponse(CpTypeOAuth2ClientCredentialsUiv2Dto value) =>
        CpTypeOAuth2ClientCredentialsUiv2Dto(value);

    public static implicit operator ApiV2CredentialProvidersResponse(CpTypeOpenAiWifV2Dto value) =>
        CpTypeOpenAiWifV2Dto(value);

    public static implicit operator ApiV2CredentialProvidersResponse(CpTypeUsernamePasswordUiv2Dto value) =>
        CpTypeUsernamePasswordUiv2Dto(value);

    public static implicit operator ApiV2CredentialProvidersResponse(CpTypeApiKeyUiv2Dto value) =>
        CpTypeApiKeyUiv2Dto(value);

    public static implicit operator ApiV2CredentialProvidersResponse(CpAwsStsV2Dto value) => CpAwsStsV2Dto(value);

    public static implicit operator ApiV2CredentialProvidersResponse(CpTypeAzureKeyVaultValueDto value) =>
        CpTypeAzureKeyVaultValueDto(value);

    public static implicit operator ApiV2CredentialProvidersResponse(CredentialProviderV2Dto value) =>
        CredentialProviderV2Dto(value);

    public TResult Match<TResult>(Func<CpTypeVaultClientTokenV2Dto, TResult> onCpTypeVaultClientTokenV2Dto,
        Func<CpTypeAzureEntraFederationV2Dto, TResult> onCpTypeAzureEntraFederationV2Dto,
        Func<CpTypeJwtTokenV2Dto, TResult> onCpTypeJwtTokenV2Dto,
        Func<CpTypeClaudeWifV2Dto, TResult> onCpTypeClaudeWifV2Dto,
        Func<CpTypeOAuth2AuthorizationCodeUiv2Dto, TResult> onCpTypeOAuth2AuthorizationCodeUiv2Dto,
        Func<CpTypeAembitAccessTokenV2Dto, TResult> onCpTypeAembitAccessTokenV2Dto,
        Func<CpGitLabManagedAccountDto, TResult> onCpGitLabManagedAccountDto,
        Func<CpTypeGoogleWorkflowIdFederationV2Dto, TResult> onCpTypeGoogleWorkflowIdFederationV2Dto,
        Func<CpTypeOAuth2ClientCredentialsUiv2Dto, TResult> onCpTypeOAuth2ClientCredentialsUiv2Dto,
        Func<CpTypeOpenAiWifV2Dto, TResult> onCpTypeOpenAiWifV2Dto,
        Func<CpTypeUsernamePasswordUiv2Dto, TResult> onCpTypeUsernamePasswordUiv2Dto,
        Func<CpTypeApiKeyUiv2Dto, TResult> onCpTypeApiKeyUiv2Dto,
        Func<CpAwsStsV2Dto, TResult> onCpAwsStsV2Dto,
        Func<CpTypeAzureKeyVaultValueDto, TResult> onCpTypeAzureKeyVaultValueDto,
        Func<CredentialProviderV2Dto, TResult> onCredentialProviderV2Dto,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCpTypeVaultClientTokenV2Dto(
                out var cpTypeVaultClientTokenV2DtoValue) => onCpTypeVaultClientTokenV2Dto(
                cpTypeVaultClientTokenV2DtoValue),
            _ when TryGetCpTypeAzureEntraFederationV2Dto(
                out var cpTypeAzureEntraFederationV2DtoValue) => onCpTypeAzureEntraFederationV2Dto(
                cpTypeAzureEntraFederationV2DtoValue),
            _ when TryGetCpTypeJwtTokenV2Dto(out var cpTypeJwtTokenV2DtoValue) => onCpTypeJwtTokenV2Dto(
                cpTypeJwtTokenV2DtoValue),
            _ when TryGetCpTypeClaudeWifV2Dto(out var cpTypeClaudeWifV2DtoValue) => onCpTypeClaudeWifV2Dto(
                cpTypeClaudeWifV2DtoValue),
            _ when TryGetCpTypeOAuth2AuthorizationCodeUiv2Dto(
                out var cpTypeOAuth2AuthorizationCodeUiv2DtoValue) => onCpTypeOAuth2AuthorizationCodeUiv2Dto(
                cpTypeOAuth2AuthorizationCodeUiv2DtoValue),
            _ when TryGetCpTypeAembitAccessTokenV2Dto(
                out var cpTypeAembitAccessTokenV2DtoValue) => onCpTypeAembitAccessTokenV2Dto(
                cpTypeAembitAccessTokenV2DtoValue),
            _ when TryGetCpGitLabManagedAccountDto(
                out var cpGitLabManagedAccountDtoValue) => onCpGitLabManagedAccountDto(cpGitLabManagedAccountDtoValue),
            _ when TryGetCpTypeGoogleWorkflowIdFederationV2Dto(
                out var cpTypeGoogleWorkflowIdFederationV2DtoValue) => onCpTypeGoogleWorkflowIdFederationV2Dto(
                cpTypeGoogleWorkflowIdFederationV2DtoValue),
            _ when TryGetCpTypeOAuth2ClientCredentialsUiv2Dto(
                out var cpTypeOAuth2ClientCredentialsUiv2DtoValue) => onCpTypeOAuth2ClientCredentialsUiv2Dto(
                cpTypeOAuth2ClientCredentialsUiv2DtoValue),
            _ when TryGetCpTypeOpenAiWifV2Dto(out var cpTypeOpenAiWifV2DtoValue) => onCpTypeOpenAiWifV2Dto(
                cpTypeOpenAiWifV2DtoValue),
            _ when TryGetCpTypeUsernamePasswordUiv2Dto(
                out var cpTypeUsernamePasswordUiv2DtoValue) => onCpTypeUsernamePasswordUiv2Dto(
                cpTypeUsernamePasswordUiv2DtoValue),
            _ when TryGetCpTypeApiKeyUiv2Dto(out var cpTypeApiKeyUiv2DtoValue) => onCpTypeApiKeyUiv2Dto(
                cpTypeApiKeyUiv2DtoValue),
            _ when TryGetCpAwsStsV2Dto(out var cpAwsStsV2DtoValue) => onCpAwsStsV2Dto(cpAwsStsV2DtoValue),
            _ when TryGetCpTypeAzureKeyVaultValueDto(
                out var cpTypeAzureKeyVaultValueDtoValue) => onCpTypeAzureKeyVaultValueDto(
                cpTypeAzureKeyVaultValueDtoValue),
            _ when TryGetCredentialProviderV2Dto(out var credentialProviderV2DtoValue) => onCredentialProviderV2Dto(
                credentialProviderV2DtoValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV2CredentialProvidersResponse)} holds no value.")
        };

    public void Match(Action<CpTypeVaultClientTokenV2Dto> onCpTypeVaultClientTokenV2Dto,
        Action<CpTypeAzureEntraFederationV2Dto> onCpTypeAzureEntraFederationV2Dto,
        Action<CpTypeJwtTokenV2Dto> onCpTypeJwtTokenV2Dto,
        Action<CpTypeClaudeWifV2Dto> onCpTypeClaudeWifV2Dto,
        Action<CpTypeOAuth2AuthorizationCodeUiv2Dto> onCpTypeOAuth2AuthorizationCodeUiv2Dto,
        Action<CpTypeAembitAccessTokenV2Dto> onCpTypeAembitAccessTokenV2Dto,
        Action<CpGitLabManagedAccountDto> onCpGitLabManagedAccountDto,
        Action<CpTypeGoogleWorkflowIdFederationV2Dto> onCpTypeGoogleWorkflowIdFederationV2Dto,
        Action<CpTypeOAuth2ClientCredentialsUiv2Dto> onCpTypeOAuth2ClientCredentialsUiv2Dto,
        Action<CpTypeOpenAiWifV2Dto> onCpTypeOpenAiWifV2Dto,
        Action<CpTypeUsernamePasswordUiv2Dto> onCpTypeUsernamePasswordUiv2Dto,
        Action<CpTypeApiKeyUiv2Dto> onCpTypeApiKeyUiv2Dto,
        Action<CpAwsStsV2Dto> onCpAwsStsV2Dto,
        Action<CpTypeAzureKeyVaultValueDto> onCpTypeAzureKeyVaultValueDto,
        Action<CredentialProviderV2Dto> onCredentialProviderV2Dto,
        Action<JsonElement> otherwise)
    {
        if (TryGetCpTypeVaultClientTokenV2Dto(out var cpTypeVaultClientTokenV2DtoValue)) onCpTypeVaultClientTokenV2Dto(
            cpTypeVaultClientTokenV2DtoValue);
        else if (TryGetCpTypeAzureEntraFederationV2Dto(
            out var cpTypeAzureEntraFederationV2DtoValue)) onCpTypeAzureEntraFederationV2Dto(
            cpTypeAzureEntraFederationV2DtoValue);
        else if (TryGetCpTypeJwtTokenV2Dto(out var cpTypeJwtTokenV2DtoValue)) onCpTypeJwtTokenV2Dto(
            cpTypeJwtTokenV2DtoValue);
        else if (TryGetCpTypeClaudeWifV2Dto(out var cpTypeClaudeWifV2DtoValue)) onCpTypeClaudeWifV2Dto(
            cpTypeClaudeWifV2DtoValue);
        else if (TryGetCpTypeOAuth2AuthorizationCodeUiv2Dto(
            out var cpTypeOAuth2AuthorizationCodeUiv2DtoValue)) onCpTypeOAuth2AuthorizationCodeUiv2Dto(
            cpTypeOAuth2AuthorizationCodeUiv2DtoValue);
        else if (TryGetCpTypeAembitAccessTokenV2Dto(
            out var cpTypeAembitAccessTokenV2DtoValue)) onCpTypeAembitAccessTokenV2Dto(
            cpTypeAembitAccessTokenV2DtoValue);
        else if (TryGetCpGitLabManagedAccountDto(out var cpGitLabManagedAccountDtoValue)) onCpGitLabManagedAccountDto(
            cpGitLabManagedAccountDtoValue);
        else if (TryGetCpTypeGoogleWorkflowIdFederationV2Dto(
            out var cpTypeGoogleWorkflowIdFederationV2DtoValue)) onCpTypeGoogleWorkflowIdFederationV2Dto(
            cpTypeGoogleWorkflowIdFederationV2DtoValue);
        else if (TryGetCpTypeOAuth2ClientCredentialsUiv2Dto(
            out var cpTypeOAuth2ClientCredentialsUiv2DtoValue)) onCpTypeOAuth2ClientCredentialsUiv2Dto(
            cpTypeOAuth2ClientCredentialsUiv2DtoValue);
        else if (TryGetCpTypeOpenAiWifV2Dto(out var cpTypeOpenAiWifV2DtoValue)) onCpTypeOpenAiWifV2Dto(
            cpTypeOpenAiWifV2DtoValue);
        else if (TryGetCpTypeUsernamePasswordUiv2Dto(
            out var cpTypeUsernamePasswordUiv2DtoValue)) onCpTypeUsernamePasswordUiv2Dto(
            cpTypeUsernamePasswordUiv2DtoValue);
        else if (TryGetCpTypeApiKeyUiv2Dto(out var cpTypeApiKeyUiv2DtoValue)) onCpTypeApiKeyUiv2Dto(
            cpTypeApiKeyUiv2DtoValue);
        else if (TryGetCpAwsStsV2Dto(out var cpAwsStsV2DtoValue)) onCpAwsStsV2Dto(cpAwsStsV2DtoValue);
        else if (TryGetCpTypeAzureKeyVaultValueDto(
            out var cpTypeAzureKeyVaultValueDtoValue)) onCpTypeAzureKeyVaultValueDto(cpTypeAzureKeyVaultValueDtoValue);
        else if (TryGetCredentialProviderV2Dto(out var credentialProviderV2DtoValue)) onCredentialProviderV2Dto(
            credentialProviderV2DtoValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV2CredentialProvidersResponse)} holds no value.");
    }

    public virtual bool Equals(ApiV2CredentialProvidersResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetCpTypeVaultClientTokenV2Dto(out var value) => other.TryGetCpTypeVaultClientTokenV2Dto(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCpTypeAzureEntraFederationV2Dto(out var value) => other.TryGetCpTypeAzureEntraFederationV2Dto(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCpTypeJwtTokenV2Dto(out var value) => other.TryGetCpTypeJwtTokenV2Dto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCpTypeClaudeWifV2Dto(out var value) => other.TryGetCpTypeClaudeWifV2Dto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCpTypeOAuth2AuthorizationCodeUiv2Dto(
                out var value) => other.TryGetCpTypeOAuth2AuthorizationCodeUiv2Dto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCpTypeAembitAccessTokenV2Dto(out var value) => other.TryGetCpTypeAembitAccessTokenV2Dto(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCpGitLabManagedAccountDto(out var value) => other.TryGetCpGitLabManagedAccountDto(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCpTypeGoogleWorkflowIdFederationV2Dto(
                out var value) => other.TryGetCpTypeGoogleWorkflowIdFederationV2Dto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCpTypeOAuth2ClientCredentialsUiv2Dto(
                out var value) => other.TryGetCpTypeOAuth2ClientCredentialsUiv2Dto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCpTypeOpenAiWifV2Dto(out var value) => other.TryGetCpTypeOpenAiWifV2Dto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCpTypeUsernamePasswordUiv2Dto(out var value) => other.TryGetCpTypeUsernamePasswordUiv2Dto(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCpTypeApiKeyUiv2Dto(out var value) => other.TryGetCpTypeApiKeyUiv2Dto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCpAwsStsV2Dto(out var value) => other.TryGetCpAwsStsV2Dto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCpTypeAzureKeyVaultValueDto(out var value) => other.TryGetCpTypeAzureKeyVaultValueDto(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCredentialProviderV2Dto(out var value) => other.TryGetCredentialProviderV2Dto(
                    out var otherValue)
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

        if (TryGetCpTypeVaultClientTokenV2Dto(out var cpTypeVaultClientTokenV2DtoValue))
        {
            hash.Add(0);
            hash.AddValue(cpTypeVaultClientTokenV2DtoValue);
        }
        else if (TryGetCpTypeAzureEntraFederationV2Dto(out var cpTypeAzureEntraFederationV2DtoValue))
        {
            hash.Add(1);
            hash.AddValue(cpTypeAzureEntraFederationV2DtoValue);
        }
        else if (TryGetCpTypeJwtTokenV2Dto(out var cpTypeJwtTokenV2DtoValue))
        {
            hash.Add(2);
            hash.AddValue(cpTypeJwtTokenV2DtoValue);
        }
        else if (TryGetCpTypeClaudeWifV2Dto(out var cpTypeClaudeWifV2DtoValue))
        {
            hash.Add(3);
            hash.AddValue(cpTypeClaudeWifV2DtoValue);
        }
        else if (TryGetCpTypeOAuth2AuthorizationCodeUiv2Dto(out var cpTypeOAuth2AuthorizationCodeUiv2DtoValue))
        {
            hash.Add(4);
            hash.AddValue(cpTypeOAuth2AuthorizationCodeUiv2DtoValue);
        }
        else if (TryGetCpTypeAembitAccessTokenV2Dto(out var cpTypeAembitAccessTokenV2DtoValue))
        {
            hash.Add(5);
            hash.AddValue(cpTypeAembitAccessTokenV2DtoValue);
        }
        else if (TryGetCpGitLabManagedAccountDto(out var cpGitLabManagedAccountDtoValue))
        {
            hash.Add(6);
            hash.AddValue(cpGitLabManagedAccountDtoValue);
        }
        else if (TryGetCpTypeGoogleWorkflowIdFederationV2Dto(out var cpTypeGoogleWorkflowIdFederationV2DtoValue))
        {
            hash.Add(7);
            hash.AddValue(cpTypeGoogleWorkflowIdFederationV2DtoValue);
        }
        else if (TryGetCpTypeOAuth2ClientCredentialsUiv2Dto(out var cpTypeOAuth2ClientCredentialsUiv2DtoValue))
        {
            hash.Add(8);
            hash.AddValue(cpTypeOAuth2ClientCredentialsUiv2DtoValue);
        }
        else if (TryGetCpTypeOpenAiWifV2Dto(out var cpTypeOpenAiWifV2DtoValue))
        {
            hash.Add(9);
            hash.AddValue(cpTypeOpenAiWifV2DtoValue);
        }
        else if (TryGetCpTypeUsernamePasswordUiv2Dto(out var cpTypeUsernamePasswordUiv2DtoValue))
        {
            hash.Add(10);
            hash.AddValue(cpTypeUsernamePasswordUiv2DtoValue);
        }
        else if (TryGetCpTypeApiKeyUiv2Dto(out var cpTypeApiKeyUiv2DtoValue))
        {
            hash.Add(11);
            hash.AddValue(cpTypeApiKeyUiv2DtoValue);
        }
        else if (TryGetCpAwsStsV2Dto(out var cpAwsStsV2DtoValue))
        {
            hash.Add(12);
            hash.AddValue(cpAwsStsV2DtoValue);
        }
        else if (TryGetCpTypeAzureKeyVaultValueDto(out var cpTypeAzureKeyVaultValueDtoValue))
        {
            hash.Add(13);
            hash.AddValue(cpTypeAzureKeyVaultValueDtoValue);
        }
        else if (TryGetCredentialProviderV2Dto(out var credentialProviderV2DtoValue))
        {
            hash.Add(14);
            hash.AddValue(credentialProviderV2DtoValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(15);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ApiV2CredentialProvidersResponseConverter : JsonConverter<ApiV2CredentialProvidersResponse>
{
    public override ApiV2CredentialProvidersResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<CpTypeVaultClientTokenV2Dto>(
            root,
            options,
            out var cpTypeVaultClientTokenV2DtoValue))
        {
            return ApiV2CredentialProvidersResponse.CpTypeVaultClientTokenV2Dto(cpTypeVaultClientTokenV2DtoValue);
        }
        if (JsonSerializer.TryDeserialize<CpTypeAzureEntraFederationV2Dto>(
            root,
            options,
            out var cpTypeAzureEntraFederationV2DtoValue))
        {
            return ApiV2CredentialProvidersResponse.CpTypeAzureEntraFederationV2Dto(
                cpTypeAzureEntraFederationV2DtoValue);
        }
        if (JsonSerializer.TryDeserialize<CpTypeJwtTokenV2Dto>(root, options, out var cpTypeJwtTokenV2DtoValue))
        {
            return ApiV2CredentialProvidersResponse.CpTypeJwtTokenV2Dto(cpTypeJwtTokenV2DtoValue);
        }
        if (JsonSerializer.TryDeserialize<CpTypeClaudeWifV2Dto>(root, options, out var cpTypeClaudeWifV2DtoValue))
        {
            return ApiV2CredentialProvidersResponse.CpTypeClaudeWifV2Dto(cpTypeClaudeWifV2DtoValue);
        }
        if (JsonSerializer.TryDeserialize<CpTypeOAuth2AuthorizationCodeUiv2Dto>(
            root,
            options,
            out var cpTypeOAuth2AuthorizationCodeUiv2DtoValue))
        {
            return ApiV2CredentialProvidersResponse.CpTypeOAuth2AuthorizationCodeUiv2Dto(
                cpTypeOAuth2AuthorizationCodeUiv2DtoValue);
        }
        if (JsonSerializer.TryDeserialize<CpTypeAembitAccessTokenV2Dto>(
            root,
            options,
            out var cpTypeAembitAccessTokenV2DtoValue))
        {
            return ApiV2CredentialProvidersResponse.CpTypeAembitAccessTokenV2Dto(cpTypeAembitAccessTokenV2DtoValue);
        }
        if (JsonSerializer.TryDeserialize<CpGitLabManagedAccountDto>(
            root,
            options,
            out var cpGitLabManagedAccountDtoValue))
        {
            return ApiV2CredentialProvidersResponse.CpGitLabManagedAccountDto(cpGitLabManagedAccountDtoValue);
        }
        if (JsonSerializer.TryDeserialize<CpTypeGoogleWorkflowIdFederationV2Dto>(
            root,
            options,
            out var cpTypeGoogleWorkflowIdFederationV2DtoValue))
        {
            return ApiV2CredentialProvidersResponse.CpTypeGoogleWorkflowIdFederationV2Dto(
                cpTypeGoogleWorkflowIdFederationV2DtoValue);
        }
        if (JsonSerializer.TryDeserialize<CpTypeOAuth2ClientCredentialsUiv2Dto>(
            root,
            options,
            out var cpTypeOAuth2ClientCredentialsUiv2DtoValue))
        {
            return ApiV2CredentialProvidersResponse.CpTypeOAuth2ClientCredentialsUiv2Dto(
                cpTypeOAuth2ClientCredentialsUiv2DtoValue);
        }
        if (JsonSerializer.TryDeserialize<CpTypeOpenAiWifV2Dto>(root, options, out var cpTypeOpenAiWifV2DtoValue))
        {
            return ApiV2CredentialProvidersResponse.CpTypeOpenAiWifV2Dto(cpTypeOpenAiWifV2DtoValue);
        }
        if (JsonSerializer.TryDeserialize<CpTypeUsernamePasswordUiv2Dto>(
            root,
            options,
            out var cpTypeUsernamePasswordUiv2DtoValue))
        {
            return ApiV2CredentialProvidersResponse.CpTypeUsernamePasswordUiv2Dto(cpTypeUsernamePasswordUiv2DtoValue);
        }
        if (JsonSerializer.TryDeserialize<CpTypeApiKeyUiv2Dto>(root, options, out var cpTypeApiKeyUiv2DtoValue))
        {
            return ApiV2CredentialProvidersResponse.CpTypeApiKeyUiv2Dto(cpTypeApiKeyUiv2DtoValue);
        }
        if (JsonSerializer.TryDeserialize<CpAwsStsV2Dto>(root, options, out var cpAwsStsV2DtoValue))
        {
            return ApiV2CredentialProvidersResponse.CpAwsStsV2Dto(cpAwsStsV2DtoValue);
        }
        if (JsonSerializer.TryDeserialize<CpTypeAzureKeyVaultValueDto>(
            root,
            options,
            out var cpTypeAzureKeyVaultValueDtoValue))
        {
            return ApiV2CredentialProvidersResponse.CpTypeAzureKeyVaultValueDto(cpTypeAzureKeyVaultValueDtoValue);
        }
        if (JsonSerializer.TryDeserialize<CredentialProviderV2Dto>(root, options, out var credentialProviderV2DtoValue))
        {
            return ApiV2CredentialProvidersResponse.CredentialProviderV2Dto(credentialProviderV2DtoValue);
        }
        return ApiV2CredentialProvidersResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ApiV2CredentialProvidersResponse value,
        JsonSerializerOptions options)
    {
        if (value.TryGetCpTypeVaultClientTokenV2Dto(out var cpTypeVaultClientTokenV2DtoValue))
        {
            JsonSerializer.Serialize(writer, cpTypeVaultClientTokenV2DtoValue, options);
        }
        else if (value.TryGetCpTypeAzureEntraFederationV2Dto(out var cpTypeAzureEntraFederationV2DtoValue))
        {
            JsonSerializer.Serialize(writer, cpTypeAzureEntraFederationV2DtoValue, options);
        }
        else if (value.TryGetCpTypeJwtTokenV2Dto(out var cpTypeJwtTokenV2DtoValue))
        {
            JsonSerializer.Serialize(writer, cpTypeJwtTokenV2DtoValue, options);
        }
        else if (value.TryGetCpTypeClaudeWifV2Dto(out var cpTypeClaudeWifV2DtoValue))
        {
            JsonSerializer.Serialize(writer, cpTypeClaudeWifV2DtoValue, options);
        }
        else if (value.TryGetCpTypeOAuth2AuthorizationCodeUiv2Dto(out var cpTypeOAuth2AuthorizationCodeUiv2DtoValue))
        {
            JsonSerializer.Serialize(writer, cpTypeOAuth2AuthorizationCodeUiv2DtoValue, options);
        }
        else if (value.TryGetCpTypeAembitAccessTokenV2Dto(out var cpTypeAembitAccessTokenV2DtoValue))
        {
            JsonSerializer.Serialize(writer, cpTypeAembitAccessTokenV2DtoValue, options);
        }
        else if (value.TryGetCpGitLabManagedAccountDto(out var cpGitLabManagedAccountDtoValue))
        {
            JsonSerializer.Serialize(writer, cpGitLabManagedAccountDtoValue, options);
        }
        else if (value.TryGetCpTypeGoogleWorkflowIdFederationV2Dto(out var cpTypeGoogleWorkflowIdFederationV2DtoValue))
        {
            JsonSerializer.Serialize(writer, cpTypeGoogleWorkflowIdFederationV2DtoValue, options);
        }
        else if (value.TryGetCpTypeOAuth2ClientCredentialsUiv2Dto(out var cpTypeOAuth2ClientCredentialsUiv2DtoValue))
        {
            JsonSerializer.Serialize(writer, cpTypeOAuth2ClientCredentialsUiv2DtoValue, options);
        }
        else if (value.TryGetCpTypeOpenAiWifV2Dto(out var cpTypeOpenAiWifV2DtoValue))
        {
            JsonSerializer.Serialize(writer, cpTypeOpenAiWifV2DtoValue, options);
        }
        else if (value.TryGetCpTypeUsernamePasswordUiv2Dto(out var cpTypeUsernamePasswordUiv2DtoValue))
        {
            JsonSerializer.Serialize(writer, cpTypeUsernamePasswordUiv2DtoValue, options);
        }
        else if (value.TryGetCpTypeApiKeyUiv2Dto(out var cpTypeApiKeyUiv2DtoValue))
        {
            JsonSerializer.Serialize(writer, cpTypeApiKeyUiv2DtoValue, options);
        }
        else if (value.TryGetCpAwsStsV2Dto(out var cpAwsStsV2DtoValue))
        {
            JsonSerializer.Serialize(writer, cpAwsStsV2DtoValue, options);
        }
        else if (value.TryGetCpTypeAzureKeyVaultValueDto(out var cpTypeAzureKeyVaultValueDtoValue))
        {
            JsonSerializer.Serialize(writer, cpTypeAzureKeyVaultValueDtoValue, options);
        }
        else if (value.TryGetCredentialProviderV2Dto(out var credentialProviderV2DtoValue))
        {
            JsonSerializer.Serialize(writer, credentialProviderV2DtoValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(ApiV2CredentialProvidersResponse)} contains no valid value to serialize.");
        }
    }
}
