using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

/// <summary>
/// The type of policy. EBS_SNAPSHOT_MANAGEMENT indicates that the policy manages the lifecycle of Amazon EBS snapshots. IMAGE_MANAGEMENT indicates that the policy manages the lifecycle of EBS-backed AMIs. EVENT_BASED_POLICY indicates that the policy automates cross-account snapshot copies for snapshots that are shared with your account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyType>))]
public sealed class PolicyType : OpenStringEnum<PolicyType>
{
    private PolicyType(string value) : base(value)
    {
    }

    public static readonly PolicyType EbsSnapshotManagement = new("EBS_SNAPSHOT_MANAGEMENT");

    public static readonly PolicyType ImageManagement = new("IMAGE_MANAGEMENT");

    public static readonly PolicyType EventBasedPolicy = new("EVENT_BASED_POLICY");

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
