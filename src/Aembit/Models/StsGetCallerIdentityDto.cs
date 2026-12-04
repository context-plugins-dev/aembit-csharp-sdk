using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;

namespace Aembit.Models;

/// <summary>
/// AWS STS GetCallerIdentity request data for identity verification
/// </summary>
public record StsGetCallerIdentityDto
{
    /// <summary>
    /// HTTP headers for AWS STS GetCallerIdentity request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headers")]
    public IReadOnlyDictionary<string, string?>? Headers
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// AWS region for STS GetCallerIdentity request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    public virtual bool Equals(StsGetCallerIdentityDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Headers.ValueEquals(other.Headers)
            && Region.ValueEquals(other.Region);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Headers);
        hash.AddValue(Region);

        return hash.ToHashCode();
    }
}
