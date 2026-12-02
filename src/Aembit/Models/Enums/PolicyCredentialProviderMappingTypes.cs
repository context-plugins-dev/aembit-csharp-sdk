using System;
using System.Text.Json.Serialization;
using Aembit.Core.Enum;

namespace Aembit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PolicyCredentialProviderMappingTypes>))]
public sealed record PolicyCredentialProviderMappingTypes : OpenStringEnum<PolicyCredentialProviderMappingTypes>
{
    private PolicyCredentialProviderMappingTypes(string value) : base(value)
    {
    }

    public static readonly PolicyCredentialProviderMappingTypes None = new("None");

    public static readonly PolicyCredentialProviderMappingTypes AccountName = new("AccountName");

    public static readonly PolicyCredentialProviderMappingTypes HttpHeader = new("HttpHeader");

    public static readonly PolicyCredentialProviderMappingTypes HttpBody = new("HttpBody");

    public static readonly PolicyCredentialProviderMappingTypes AccessKeyId = new("AccessKeyId");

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
