using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Extensions;
using AmazonDataLifecycleManager.Core.Models;

namespace AmazonDataLifecycleManager.Models;

public record Schedule
{
    /// <summary>
    /// The name of the schedule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Copy all user-defined tags on a source volume to snapshots of the volume created by this policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CopyTags")]
    public bool? CopyTags { get; init; }

    /// <summary>
    /// The tags to apply to policy-created resources. These user-defined tags are in addition to the Amazon Web Services-added lifecycle tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagsToAdd")]
    public IReadOnlyList<Tag>? TagsToAdd { get; init; }

    /// <summary>
    /// [AMI policies and snapshot policies that target instances only] A collection of key/value pairs with values determined dynamically when the policy is executed. Keys may be any valid Amazon EC2 tag key. Values must be in one of the two following formats: $(instance-id) or $(timestamp). Variable tags are only valid for EBS Snapshot Management – Instance policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VariableTags")]
    public IReadOnlyList<Tag>? VariableTags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateRule")]
    public CreateRule? CreateRule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetainRule")]
    public RetainRule? RetainRule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FastRestoreRule")]
    public FastRestoreRule? FastRestoreRule { get; init; }

    /// <summary>
    /// Specifies a rule for copying snapshots or AMIs across Regions. You can't specify cross-Region copy rules for policies that create snapshots on an Outpost or in a Local Zone. If the policy creates snapshots in a Region, then snapshots can be copied to up to three Regions or Outposts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossRegionCopyRules")]
    public IReadOnlyList<CrossRegionCopyRule>? CrossRegionCopyRules { get; init; }

    /// <summary>
    /// [Custom snapshot policies only] The rule for sharing snapshots with other Amazon Web Services accounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShareRules")]
    public IReadOnlyList<ShareRule>? ShareRules { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeprecateRule")]
    public DeprecateRule? DeprecateRule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArchiveRule")]
    public ArchiveRule? ArchiveRule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Schedule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && CopyTags.ValueEquals(other.CopyTags)
            && TagsToAdd.ValueEquals(other.TagsToAdd)
            && VariableTags.ValueEquals(other.VariableTags)
            && CreateRule.ValueEquals(other.CreateRule)
            && RetainRule.ValueEquals(other.RetainRule)
            && FastRestoreRule.ValueEquals(other.FastRestoreRule)
            && CrossRegionCopyRules.ValueEquals(other.CrossRegionCopyRules)
            && ShareRules.ValueEquals(other.ShareRules)
            && DeprecateRule.ValueEquals(other.DeprecateRule)
            && ArchiveRule.ValueEquals(other.ArchiveRule)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(CopyTags);
        hash.AddValue(TagsToAdd);
        hash.AddValue(VariableTags);
        hash.AddValue(CreateRule);
        hash.AddValue(RetainRule);
        hash.AddValue(FastRestoreRule);
        hash.AddValue(CrossRegionCopyRules);
        hash.AddValue(ShareRules);
        hash.AddValue(DeprecateRule);
        hash.AddValue(ArchiveRule);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
