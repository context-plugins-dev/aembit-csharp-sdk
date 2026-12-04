using System;
using System.Text.Json.Serialization;
using Aembit.Core.Enum;

namespace Aembit.Models.Enums;

/// <summary>
/// The protocol used to connect to the target resource. Default is TCP.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransportProtocolServerWorkloadDetails>))]
public sealed class TransportProtocolServerWorkloadDetails : OpenStringEnum<TransportProtocolServerWorkloadDetails>
{
    private TransportProtocolServerWorkloadDetails(string value) : base(value)
    {
    }

    public static readonly TransportProtocolServerWorkloadDetails Tcp = new("TCP");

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
