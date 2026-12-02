using System;
using System.Text.Json.Serialization;
using Aembit.Core.Enum;

namespace Aembit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TrustProviderSecretType>))]
public sealed record TrustProviderSecretType : OpenStringEnum<TrustProviderSecretType>
{
    private TrustProviderSecretType(string value) : base(value)
    {
    }

    public static readonly TrustProviderSecretType Certificate = new("Certificate");

    public static readonly TrustProviderSecretType SymmetricKey = new("SymmetricKey");

    public TResult Match<TResult>(Func<TResult> onCertificate,
        Func<TResult> onSymmetricKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Certificate => onCertificate(),
            _ when this == SymmetricKey => onSymmetricKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onCertificate, Action onSymmetricKey, Action<string> otherwise)
    {
        if (this == Certificate) onCertificate();
        else if (this == SymmetricKey) onSymmetricKey();
        else otherwise(Value);
    }
}
