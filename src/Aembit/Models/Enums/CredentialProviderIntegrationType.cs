using System;
using System.Text.Json.Serialization;
using Aembit.Core.Enum;

namespace Aembit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CredentialProviderIntegrationType>))]
public sealed record CredentialProviderIntegrationType : OpenStringEnum<CredentialProviderIntegrationType>
{
    private CredentialProviderIntegrationType(string value) : base(value)
    {
    }

    public static readonly CredentialProviderIntegrationType GitLab = new("GitLab");

    public static readonly CredentialProviderIntegrationType AwsIamRole = new("AwsIamRole");

    public static readonly CredentialProviderIntegrationType AzureEntraFederation = new("AzureEntraFederation");

    public TResult Match<TResult>(Func<TResult> onGitLab,
        Func<TResult> onAwsIamRole,
        Func<TResult> onAzureEntraFederation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GitLab => onGitLab(),
            _ when this == AwsIamRole => onAwsIamRole(),
            _ when this == AzureEntraFederation => onAzureEntraFederation(),
            _ => otherwise(Value)
        };

    public void Match(Action onGitLab, Action onAwsIamRole, Action onAzureEntraFederation, Action<string> otherwise)
    {
        if (this == GitLab) onGitLab();
        else if (this == AwsIamRole) onAwsIamRole();
        else if (this == AzureEntraFederation) onAzureEntraFederation();
        else otherwise(Value);
    }
}
