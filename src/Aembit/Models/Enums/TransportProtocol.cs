using System;
using System.Text.Json.Serialization;
using Aembit.Core.Enum;

namespace Aembit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TransportProtocol>))]
public sealed record TransportProtocol : OpenStringEnum<TransportProtocol>
{
    private TransportProtocol(string value) : base(value)
    {
    }

    public static readonly TransportProtocol Tcp = new("TCP");

    public TResult Match<TResult>(Func<TResult> onTcp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tcp => onTcp(),
            _ => otherwise(Value)
        };

    public void Match(Action onTcp, Action<string> otherwise)
    {
        if (this == Tcp) onTcp();
        else otherwise(Value);
    }
}
