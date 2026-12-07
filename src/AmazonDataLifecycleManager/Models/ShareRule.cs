using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Extensions;
using AmazonDataLifecycleManager.Core.Models;
using AmazonDataLifecycleManager.Models.Enums;

namespace AmazonDataLifecycleManager.Models;

public record ShareRule
{
    /// <summary>
    /// The IDs of the Amazon Web Services accounts with which to share the snapshots.
    /// </summary>
    [JsonPropertyName("TargetAccounts")]
    public required IReadOnlyList<string> TargetAccounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The period after which snapshots that are shared with other Amazon Web Services accounts are automatically unshared.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnshareInterval")]
    public int? UnshareInterval { get; init; }

    /// <summary>
    /// The unit of time for the automatic unsharing interval.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnshareIntervalUnit")]
    public UnshareIntervalUnit? UnshareIntervalUnit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ShareRule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetAccounts.ValueEquals(other.TargetAccounts)
            && UnshareInterval.ValueEquals(other.UnshareInterval)
            && UnshareIntervalUnit.ValueEquals(other.UnshareIntervalUnit)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetAccounts);
        hash.AddValue(UnshareInterval);
        hash.AddValue(UnshareIntervalUnit);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
