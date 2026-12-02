using System;
using System.Text.Json.Serialization;

namespace Aembit.Models;

/// <summary>
/// Represents a mapping of an SSO attribute to an Aembit role
/// </summary>
public record SsoStatementRoleMappingDto
{
    /// <summary>
    /// SSO Attribute name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributeName")]
    public string? AttributeName { get; init; }

    /// <summary>
    /// SSO Attribute value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributeValue")]
    public string? AttributeValue { get; init; }

    /// <summary>
    /// Aembit Role ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleExternalId")]
    public Guid? RoleExternalId { get; init; }
}
