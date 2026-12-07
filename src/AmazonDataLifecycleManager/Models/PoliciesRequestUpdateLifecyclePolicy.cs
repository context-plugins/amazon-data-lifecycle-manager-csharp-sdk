using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Extensions;
using AmazonDataLifecycleManager.Core.Models;
using AmazonDataLifecycleManager.Models.Enums;

namespace AmazonDataLifecycleManager.Models;

public record PoliciesRequestUpdateLifecyclePolicy
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role used to run the operations specified by the lifecycle policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    /// <summary>
    /// The desired activation state of the lifecycle policy after creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StatePoliciesRequestUpdateLifecyclePolicy? State { get; init; }

    /// <summary>
    /// A description of the lifecycle policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyDetails")]
    public PolicyDetails? PolicyDetails { get; init; }

    /// <summary>
    /// [Default policies only] Specifies how often the policy should run and create snapshots or AMIs. The creation frequency can range from 1 to 7 days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateInterval")]
    public int? CreateInterval { get; init; }

    /// <summary>
    /// [Default policies only] Specifies how long the policy should retain snapshots or AMIs before deleting them. The retention period can range from 2 to 14 days, but it must be greater than the creation frequency to ensure that the policy retains at least 1 snapshot or AMI at any given time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetainInterval")]
    public int? RetainInterval { get; init; }

    /// <summary>
    /// [Default policies only] Indicates whether the policy should copy tags from the source resource to the snapshot or AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CopyTags")]
    public bool? CopyTags { get; init; }

    /// <summary>
    /// [Default policies only] Defines the snapshot or AMI retention behavior for the policy if the source volume or instance is deleted, or if the policy enters the error, disabled, or deleted state. By default (ExtendDeletion=false): If a source resource is deleted, Amazon Data Lifecycle Manager will continue to delete previously created snapshots or AMIs, up to but not including the last one, based on the specified retention period. If you want Amazon Data Lifecycle Manager to delete all snapshots or AMIs, including the last one, specify true. If a policy enters the error, disabled, or deleted sta
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtendDeletion")]
    public bool? ExtendDeletion { get; init; }

    /// <summary>
    /// [Default policies only] Specifies destination Regions for snapshot or AMI copies. You can specify up to 3 destination Regions. If you do not want to create cross-Region copies, omit this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossRegionCopyTargets")]
    public IReadOnlyList<CrossRegionCopyTarget>? CrossRegionCopyTargets { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Exclusions")]
    public Exclusions? Exclusions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PoliciesRequestUpdateLifecyclePolicy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && State.ValueEquals(other.State)
            && Description.ValueEquals(other.Description)
            && PolicyDetails.ValueEquals(other.PolicyDetails)
            && CreateInterval.ValueEquals(other.CreateInterval)
            && RetainInterval.ValueEquals(other.RetainInterval)
            && CopyTags.ValueEquals(other.CopyTags)
            && ExtendDeletion.ValueEquals(other.ExtendDeletion)
            && CrossRegionCopyTargets.ValueEquals(other.CrossRegionCopyTargets)
            && Exclusions.ValueEquals(other.Exclusions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(State);
        hash.AddValue(Description);
        hash.AddValue(PolicyDetails);
        hash.AddValue(CreateInterval);
        hash.AddValue(RetainInterval);
        hash.AddValue(CopyTags);
        hash.AddValue(ExtendDeletion);
        hash.AddValue(CrossRegionCopyTargets);
        hash.AddValue(Exclusions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
