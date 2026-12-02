using System;
using System.Text.Json.Serialization;
using Aembit.Core.Enum;

namespace Aembit.Models.Enums;

/// <summary>
/// Mapping Type
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyCredentialProviderMappingTypes2>))]
public sealed record PolicyCredentialProviderMappingTypes2 : OpenStringEnum<PolicyCredentialProviderMappingTypes2>
{
    private PolicyCredentialProviderMappingTypes2(string value) : base(value)
    {
    }

    public static readonly PolicyCredentialProviderMappingTypes2 None = new("None");

    public static readonly PolicyCredentialProviderMappingTypes2 AccountName = new("AccountName");

    public static readonly PolicyCredentialProviderMappingTypes2 HttpHeader = new("HttpHeader");

    public static readonly PolicyCredentialProviderMappingTypes2 HttpBody = new("HttpBody");

    public static readonly PolicyCredentialProviderMappingTypes2 AccessKeyId = new("AccessKeyId");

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
