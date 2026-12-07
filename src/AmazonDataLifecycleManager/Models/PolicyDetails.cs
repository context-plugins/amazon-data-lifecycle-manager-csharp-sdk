using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Extensions;
using AmazonDataLifecycleManager.Core.Models;
using AmazonDataLifecycleManager.Models.Enums;

namespace AmazonDataLifecycleManager.Models;

public record PolicyDetails
{
    /// <summary>
    /// The type of policy. Specify EBS_SNAPSHOT_MANAGEMENT to create a lifecycle policy that manages the lifecycle of Amazon EBS snapshots. Specify IMAGE_MANAGEMENT to create a lifecycle policy that manages the lifecycle of EBS-backed AMIs. Specify EVENT_BASED_POLICY to create an event-based policy that performs specific actions when a defined event occurs in your Amazon Web Services account. The default is EBS_SNAPSHOT_MANAGEMENT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyType")]
    public PolicyTypePolicyDetails? PolicyType { get; init; }

    /// <summary>
    /// [Custom snapshot policies only] The target resource type for snapshot and AMI lifecycle policies. Use VOLUME to create snapshots of individual volumes or use INSTANCE to create multi-volume snapshots from the volumes for an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTypes")]
    public IReadOnlyList<ResourceType>? ResourceTypes { get; init; }

    /// <summary>
    /// [Custom snapshot and AMI policies only] The location of the resources to backup. If the source resources are located in a Region, specify CLOUD. In this case, the policy targets all resources of the specified type with matching target tags across all Availability Zones in the Region. [Custom snapshot policies only] If the source resources are located in a Local Zone, specify LOCAL_ZONE. In this case, the policy targets all resources of the specified type with matching target tags across all Local Zones in the Region. If the source resources are located on an Outpost in your account, specify OU
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceLocations")]
    public IReadOnlyList<ResourceLocation>? ResourceLocations { get; init; }

    /// <summary>
    /// [Custom snapshot and AMI policies only] The single tag that identifies targeted resources for this policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetTags")]
    public IReadOnlyList<Tag>? TargetTags { get; init; }

    /// <summary>
    /// [Custom snapshot and AMI policies only] The schedules of policy-defined actions for snapshot and AMI lifecycle policies. A policy can have up to four schedules—one mandatory schedule and up to three optional schedules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Schedules")]
    public IReadOnlyList<Schedule>? Schedules { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Parameters")]
    public Parameters? Parameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventSource")]
    public EventSource? EventSource { get; init; }

    /// <summary>
    /// [Event-based policies only] The actions to be performed when the event-based policy is activated. You can specify only one action per policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Actions")]
    public IReadOnlyList<ActionModel>? Actions { get; init; }

    /// <summary>
    /// The type of policy to create. Specify one of the following: SIMPLIFIED To create a default policy. STANDARD To create a custom policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyLanguage")]
    public PolicyLanguage? PolicyLanguage { get; init; }

    /// <summary>
    /// [Default policies only] Specify the type of default policy to create. To create a default policy for EBS snapshots, that creates snapshots of all volumes in the Region that do not have recent backups, specify VOLUME. To create a default policy for EBS-backed AMIs, that creates EBS-backed AMIs from all instances in the Region that do not have recent backups, specify INSTANCE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public ResourceTypePolicyDetails? ResourceType { get; init; }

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
    /// [Default policies only] Specifies destination Regions for snapshot or AMI copies. You can specify up to 3 destination Regions. If you do not want to create cross-Region copies, omit this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossRegionCopyTargets")]
    public IReadOnlyList<CrossRegionCopyTarget>? CrossRegionCopyTargets { get; init; }

    /// <summary>
    /// [Default policies only] Defines the snapshot or AMI retention behavior for the policy if the source volume or instance is deleted, or if the policy enters the error, disabled, or deleted state. By default (ExtendDeletion=false): If a source resource is deleted, Amazon Data Lifecycle Manager will continue to delete previously created snapshots or AMIs, up to but not including the last one, based on the specified retention period. If you want Amazon Data Lifecycle Manager to delete all snapshots or AMIs, including the last one, specify true. If a policy enters the error, disabled, or deleted sta
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtendDeletion")]
    public bool? ExtendDeletion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Exclusions")]
    public Exclusions? Exclusions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PolicyDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyType.ValueEquals(other.PolicyType)
            && ResourceTypes.ValueEquals(other.ResourceTypes)
            && ResourceLocations.ValueEquals(other.ResourceLocations)
            && TargetTags.ValueEquals(other.TargetTags)
            && Schedules.ValueEquals(other.Schedules)
            && Parameters.ValueEquals(other.Parameters)
            && EventSource.ValueEquals(other.EventSource)
            && Actions.ValueEquals(other.Actions)
            && PolicyLanguage.ValueEquals(other.PolicyLanguage)
            && ResourceType.ValueEquals(other.ResourceType)
            && CreateInterval.ValueEquals(other.CreateInterval)
            && RetainInterval.ValueEquals(other.RetainInterval)
            && CopyTags.ValueEquals(other.CopyTags)
            && CrossRegionCopyTargets.ValueEquals(other.CrossRegionCopyTargets)
            && ExtendDeletion.ValueEquals(other.ExtendDeletion)
            && Exclusions.ValueEquals(other.Exclusions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyType);
        hash.AddValue(ResourceTypes);
        hash.AddValue(ResourceLocations);
        hash.AddValue(TargetTags);
        hash.AddValue(Schedules);
        hash.AddValue(Parameters);
        hash.AddValue(EventSource);
        hash.AddValue(Actions);
        hash.AddValue(PolicyLanguage);
        hash.AddValue(ResourceType);
        hash.AddValue(CreateInterval);
        hash.AddValue(RetainInterval);
        hash.AddValue(CopyTags);
        hash.AddValue(CrossRegionCopyTargets);
        hash.AddValue(ExtendDeletion);
        hash.AddValue(Exclusions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
