using System;
using System.Text.Json.Serialization;
using Aembit.Core.Enum;

namespace Aembit.Models.Enums;

/// <summary>
/// Type of credential being requested from your configured Credential Provider.
/// Note: Use 'OAuthToken' for Azure Entra ID, Microsoft, and generic OAuth2 providers.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CredentialProviderTypes>))]
public sealed record CredentialProviderTypes : OpenStringEnum<CredentialProviderTypes>
{
    private CredentialProviderTypes(string value) : base(value)
    {
    }

    public static readonly CredentialProviderTypes Unknown = new("Unknown");

    public static readonly CredentialProviderTypes ApiKey = new("ApiKey");

    public static readonly CredentialProviderTypes UsernamePassword = new("UsernamePassword");

    public static readonly CredentialProviderTypes GoogleWorkloadIdentityFederation = new(
        "GoogleWorkloadIdentityFederation");

    public static readonly CredentialProviderTypes OAuthToken = new("OAuthToken");

    public static readonly CredentialProviderTypes AwsStsFederation = new("AwsStsFederation");

    public static readonly CredentialProviderTypes X509Svid = new("X509Svid");

    public TResult Match<TResult>(Func<TResult> onUnknown,
        Func<TResult> onApiKey,
        Func<TResult> onUsernamePassword,
        Func<TResult> onGoogleWorkloadIdentityFederation,
        Func<TResult> onOAuthToken,
        Func<TResult> onAwsStsFederation,
        Func<TResult> onX509Svid,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unknown => onUnknown(),
            _ when this == ApiKey => onApiKey(),
            _ when this == UsernamePassword => onUsernamePassword(),
            _ when this == GoogleWorkloadIdentityFederation => onGoogleWorkloadIdentityFederation(),
            _ when this == OAuthToken => onOAuthToken(),
            _ when this == AwsStsFederation => onAwsStsFederation(),
            _ when this == X509Svid => onX509Svid(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknown,
        Action onApiKey,
        Action onUsernamePassword,
        Action onGoogleWorkloadIdentityFederation,
        Action onOAuthToken,
        Action onAwsStsFederation,
        Action onX509Svid,
        Action<string> otherwise)
    {
        if (this == Unknown) onUnknown();
        else if (this == ApiKey) onApiKey();
        else if (this == UsernamePassword) onUsernamePassword();
        else if (this == GoogleWorkloadIdentityFederation) onGoogleWorkloadIdentityFederation();
        else if (this == OAuthToken) onOAuthToken();
        else if (this == AwsStsFederation) onAwsStsFederation();
        else if (this == X509Svid) onX509Svid();
        else otherwise(Value);
    }
}
