using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

/// <summary>
/// The type of policy. Specify EBS_SNAPSHOT_MANAGEMENT to create a lifecycle policy that manages the lifecycle of Amazon EBS snapshots. Specify IMAGE_MANAGEMENT to create a lifecycle policy that manages the lifecycle of EBS-backed AMIs. Specify EVENT_BASED_POLICY to create an event-based policy that performs specific actions when a defined event occurs in your Amazon Web Services account. The default is EBS_SNAPSHOT_MANAGEMENT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyTypePolicyDetails>))]
public sealed class PolicyTypePolicyDetails : OpenStringEnum<PolicyTypePolicyDetails>
{
    private PolicyTypePolicyDetails(string value) : base(value)
    {
    }

    public static readonly PolicyTypePolicyDetails EbsSnapshotManagement = new("EBS_SNAPSHOT_MANAGEMENT");

    public static readonly PolicyTypePolicyDetails ImageManagement = new("IMAGE_MANAGEMENT");

    public static readonly PolicyTypePolicyDetails EventBasedPolicy = new("EVENT_BASED_POLICY");

    public TResult Match<TResult>(Func<TResult> onEbsSnapshotManagement,
        Func<TResult> onImageManagement,
        Func<TResult> onEventBasedPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EbsSnapshotManagement => onEbsSnapshotManagement(),
            _ when this == ImageManagement => onImageManagement(),
            _ when this == EventBasedPolicy => onEventBasedPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onEbsSnapshotManagement,
        Action onImageManagement,
        Action onEventBasedPolicy,
        Action<string> otherwise)
    {
        if (this == EbsSnapshotManagement) onEbsSnapshotManagement();
        else if (this == ImageManagement) onImageManagement();
        else if (this == EventBasedPolicy) onEventBasedPolicy();
        else otherwise(Value);
    }
}
