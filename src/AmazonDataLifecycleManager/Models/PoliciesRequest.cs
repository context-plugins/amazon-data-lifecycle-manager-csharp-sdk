using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Extensions;
using AmazonDataLifecycleManager.Core.Models;
using AmazonDataLifecycleManager.Models.Enums;

namespace AmazonDataLifecycleManager.Models;

public record PoliciesRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role used to run the operations specified by the lifecycle policy.
    /// </summary>
    [JsonPropertyName("ExecutionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the lifecycle policy. The characters ^[0-9A-Za-z _-]+$ are supported.
    /// </summary>
    [JsonPropertyName("Description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The activation state of the lifecycle policy after creation.
    /// </summary>
    [JsonPropertyName("State")]
    public required StatePoliciesRequest State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyDetails")]
    public PolicyDetails? PolicyDetails { get; init; }

    /// <summary>
    /// The tags to apply to the lifecycle policy during creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// [Default policies only] Specify the type of default policy to create. To create a default policy for EBS snapshots, that creates snapshots of all volumes in the Region that do not have recent backups, specify VOLUME. To create a default policy for EBS-backed AMIs, that creates EBS-backed AMIs from all instances in the Region that do not have recent backups, specify INSTANCE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultPolicy")]
    public DefaultPolicy? DefaultPolicy { get; init; }

    /// <summary>
    /// [Default policies only] Specifies how often the policy should run and create snapshots or AMIs. The creation frequency can range from 1 to 7 days. If you do not specify a value, the default is 1. Default: 1
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateInterval")]
    public int? CreateInterval { get; init; }

    /// <summary>
    /// [Default policies only] Specifies how long the policy should retain snapshots or AMIs before deleting them. The retention period can range from 2 to 14 days, but it must be greater than the creation frequency to ensure that the policy retains at least 1 snapshot or AMI at any given time. If you do not specify a value, the default is 7. Default: 7
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetainInterval")]
    public int? RetainInterval { get; init; }

    /// <summary>
    /// [Default policies only] Indicates whether the policy should copy tags from the source resource to the snapshot or AMI. If you do not specify a value, the default is false. Default: false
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

    public virtual bool Equals(PoliciesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && Description.ValueEquals(other.Description)
            && State.ValueEquals(other.State)
            && PolicyDetails.ValueEquals(other.PolicyDetails)
            && Tags.ValueEquals(other.Tags)
            && DefaultPolicy.ValueEquals(other.DefaultPolicy)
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
        hash.AddValue(Description);
        hash.AddValue(State);
        hash.AddValue(PolicyDetails);
        hash.AddValue(Tags);
        hash.AddValue(DefaultPolicy);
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
