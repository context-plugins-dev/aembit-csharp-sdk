using System;
using System.Text.Json.Serialization;
using Aembit.Core.Enum;

namespace Aembit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<LogStreamDestinationType>))]
public sealed record LogStreamDestinationType : OpenStringEnum<LogStreamDestinationType>
{
    private LogStreamDestinationType(string value) : base(value)
    {
    }

    public static readonly LogStreamDestinationType AwsS3Bucket = new("AwsS3Bucket");

    public static readonly LogStreamDestinationType GcsBucket = new("GcsBucket");

    public static readonly LogStreamDestinationType SplunkHttpEventCollector = new("SplunkHttpEventCollector");

    public static readonly LogStreamDestinationType CrowdstrikeHttpEventCollector = new(
        "CrowdstrikeHttpEventCollector");

    public TResult Match<TResult>(Func<TResult> onAwsS3Bucket,
        Func<TResult> onGcsBucket,
        Func<TResult> onSplunkHttpEventCollector,
        Func<TResult> onCrowdstrikeHttpEventCollector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsS3Bucket => onAwsS3Bucket(),
            _ when this == GcsBucket => onGcsBucket(),
            _ when this == SplunkHttpEventCollector => onSplunkHttpEventCollector(),
            _ when this == CrowdstrikeHttpEventCollector => onCrowdstrikeHttpEventCollector(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsS3Bucket,
        Action onGcsBucket,
        Action onSplunkHttpEventCollector,
        Action onCrowdstrikeHttpEventCollector,
        Action<string> otherwise)
    {
        if (this == AwsS3Bucket) onAwsS3Bucket();
        else if (this == GcsBucket) onGcsBucket();
        else if (this == SplunkHttpEventCollector) onSplunkHttpEventCollector();
        else if (this == CrowdstrikeHttpEventCollector) onCrowdstrikeHttpEventCollector();
        else otherwise(Value);
    }
}
