using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Extensions;
using AmazonDataLifecycleManager.Core.Models;

namespace AmazonDataLifecycleManager.Models;

public record Exclusions
{
    /// <summary>
    /// [Default policies for EBS snapshots only] Indicates whether to exclude volumes that are attached to instances as the boot volume. If you exclude boot volumes, only volumes attached as data (non-boot) volumes will be backed up by the policy. To exclude boot volumes, specify true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeBootVolumes")]
    public bool? ExcludeBootVolumes { get; init; }

    /// <summary>
    /// [Default policies for EBS snapshots only] Specifies the volume types to exclude. Volumes of the specified types will not be targeted by the policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeVolumeTypes")]
    public IReadOnlyList<string>? ExcludeVolumeTypes { get; init; }

    /// <summary>
    /// [Default policies for EBS-backed AMIs only] Specifies whether to exclude volumes that have specific tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeTags")]
    public IReadOnlyList<Tag>? ExcludeTags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Exclusions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExcludeBootVolumes.ValueEquals(other.ExcludeBootVolumes)
            && ExcludeVolumeTypes.ValueEquals(other.ExcludeVolumeTypes)
            && ExcludeTags.ValueEquals(other.ExcludeTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExcludeBootVolumes);
        hash.AddValue(ExcludeVolumeTypes);
        hash.AddValue(ExcludeTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
