using System;
using System.Text.Json.Serialization;
using Aembit.Core.Enum;

namespace Aembit.Models.Enums;

/// <summary>
/// The protocol used to connect to the target resource. Default is TCP.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransportProtocol2>))]
public sealed record TransportProtocol2 : OpenStringEnum<TransportProtocol2>
{
    private TransportProtocol2(string value) : base(value)
    {
    }

    public static readonly TransportProtocol2 Tcp = new("TCP");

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
