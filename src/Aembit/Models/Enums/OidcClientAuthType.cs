using System;
using System.Text.Json.Serialization;
using Aembit.Core.Enum;

namespace Aembit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OidcClientAuthType>))]
public sealed record OidcClientAuthType : OpenStringEnum<OidcClientAuthType>
{
    private OidcClientAuthType(string value) : base(value)
    {
    }

    public static readonly OidcClientAuthType KeyPair = new("KeyPair");

    public static readonly OidcClientAuthType ClientSecret = new("ClientSecret");

    public TResult Match<TResult>(Func<TResult> onKeyPair,
        Func<TResult> onClientSecret,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyPair => onKeyPair(),
            _ when this == ClientSecret => onClientSecret(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyPair, Action onClientSecret, Action<string> otherwise)
    {
        if (this == KeyPair) onKeyPair();
        else if (this == ClientSecret) onClientSecret();
        else otherwise(Value);
    }
}
