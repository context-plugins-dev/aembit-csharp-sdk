using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;
using Aembit.Models.AnyOf;

namespace Aembit.Models;

/// <summary>
/// Page of Credential Providers
/// </summary>
public record CredentialProviderV2DtoCredentialProviderListDto
{
    /// <summary>
    /// Page of entities
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("page")]
    public int? Page { get; init; }

    /// <summary>
    /// Number of entities requested for the current page
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("perPage")]
    public int? PerPage { get; init; }

    /// <summary>
    /// Ordering criteria used for the current page
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("order")]
    public string? Order { get; init; }

    /// <summary>
    /// HTTP Status Code of the response
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusCode")]
    public int? StatusCode { get; init; }

    /// <summary>
    /// Total number of Credential Providers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordsTotal")]
    public int? RecordsTotal { get; init; }

    /// <summary>
    /// Page of Credential Providers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialProviders")]
    public IReadOnlyList<CredentialProviderModel>? CredentialProviders { get; init; }

    public virtual bool Equals(CredentialProviderV2DtoCredentialProviderListDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Page.ValueEquals(other.Page)
            && PerPage.ValueEquals(other.PerPage)
            && Order.ValueEquals(other.Order)
            && StatusCode.ValueEquals(other.StatusCode)
            && RecordsTotal.ValueEquals(other.RecordsTotal)
            && CredentialProviders.ValueEquals(other.CredentialProviders);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Page);
        hash.AddValue(PerPage);
        hash.AddValue(Order);
        hash.AddValue(StatusCode);
        hash.AddValue(RecordsTotal);
        hash.AddValue(CredentialProviders);

        return hash.ToHashCode();
    }
}
