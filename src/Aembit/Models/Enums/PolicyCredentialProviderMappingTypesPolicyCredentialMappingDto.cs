using System;
using System.Text.Json.Serialization;
using Aembit.Core.Enum;

namespace Aembit.Models.Enums;

/// <summary>
/// Mapping Type
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyCredentialProviderMappingTypesPolicyCredentialMappingDto>))]
public sealed class PolicyCredentialProviderMappingTypesPolicyCredentialMappingDto : OpenStringEnum<PolicyCredentialProviderMappingTypesPolicyCredentialMappingDto>
{
    private PolicyCredentialProviderMappingTypesPolicyCredentialMappingDto(string value) : base(value)
    {
    }

    public static readonly PolicyCredentialProviderMappingTypesPolicyCredentialMappingDto None = new("None");

    public static readonly PolicyCredentialProviderMappingTypesPolicyCredentialMappingDto AccountName = new(
        "AccountName");

    public static readonly PolicyCredentialProviderMappingTypesPolicyCredentialMappingDto HttpHeader = new(
        "HttpHeader");

    public static readonly PolicyCredentialProviderMappingTypesPolicyCredentialMappingDto HttpBody = new("HttpBody");

    public static readonly PolicyCredentialProviderMappingTypesPolicyCredentialMappingDto AccessKeyId = new(
        "AccessKeyId");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onAccountName,
        Func<TResult> onHttpHeader,
        Func<TResult> onHttpBody,
        Func<TResult> onAccessKeyId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == AccountName => onAccountName(),
            _ when this == HttpHeader => onHttpHeader(),
            _ when this == HttpBody => onHttpBody(),
            _ when this == AccessKeyId => onAccessKeyId(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onAccountName,
        Action onHttpHeader,
        Action onHttpBody,
        Action onAccessKeyId,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == AccountName) onAccountName();
        else if (this == HttpHeader) onHttpHeader();
        else if (this == HttpBody) onHttpBody();
        else if (this == AccessKeyId) onAccessKeyId();
        else otherwise(Value);
    }
}
