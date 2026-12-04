using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Aembit.Core.Extensions;
using Aembit.Core.Validation;
using Aembit.Core.Validation.Attributes;

namespace Aembit.Models;

public record UserDto
{
    [JsonPropertyName("email")]
    [MinLength(1)]
    [Format(FormatKind.Email)]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public Guid? ExternalId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roles")]
    public IReadOnlyList<Guid>? Roles { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rolesDetails")]
    public IReadOnlyList<RoleDto>? RolesDetails { get; init; }

    [JsonPropertyName("firstName")]
    [StringLength(64, MinimumLength = 2)]
    public required string FirstName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("lastName")]
    [StringLength(64, MinimumLength = 2)]
    public required string LastName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phoneNumber")]
    public string? PhoneNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isActive")]
    public bool? IsActive { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("twoFactorEnabled")]
    public bool? TwoFactorEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isLocked")]
    public bool? IsLocked { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<TagDto>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userTokens")]
    public IReadOnlyList<UserTokensDto>? UserTokens { get; init; }

    public virtual bool Equals(UserDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Email.ValueEquals(other.Email)
            && ExternalId.ValueEquals(other.ExternalId)
            && Roles.ValueEquals(other.Roles)
            && RolesDetails.ValueEquals(other.RolesDetails)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && PhoneNumber.ValueEquals(other.PhoneNumber)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && IsActive.ValueEquals(other.IsActive)
            && TwoFactorEnabled.ValueEquals(other.TwoFactorEnabled)
            && IsLocked.ValueEquals(other.IsLocked)
            && Tags.ValueEquals(other.Tags)
            && UserTokens.ValueEquals(other.UserTokens);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Email);
        hash.AddValue(ExternalId);
        hash.AddValue(Roles);
        hash.AddValue(RolesDetails);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(PhoneNumber);
        hash.AddValue(CreatedAt);
        hash.AddValue(IsActive);
        hash.AddValue(TwoFactorEnabled);
        hash.AddValue(IsLocked);
        hash.AddValue(Tags);
        hash.AddValue(UserTokens);

        return hash.ToHashCode();
    }
}
