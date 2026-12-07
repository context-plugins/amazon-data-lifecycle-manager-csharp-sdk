using System.Collections.Generic;
using AmazonDataLifecycleManager.Models.Enums;

namespace AmazonDataLifecycleManager.Requests.LifecyclePolicies;

/// <summary>
/// The inputs of the GetLifecyclePolicies operation.
/// </summary>
public sealed record GetLifecyclePoliciesRequest
{
    /// <summary>
    /// The identifiers of the data lifecycle policies.
    /// </summary>
    public IReadOnlyList<string>? PolicyIds { get; init; }

    /// <summary>
    /// The activation state.
    /// </summary>
    public StateGetLifecyclePolicies? State { get; init; }

    /// <summary>
    /// The resource type.
    /// </summary>
    public IReadOnlyList<ResourceType>? ResourceTypes { get; init; }

    /// <summary>
    /// The target tag for a policy. Tags are strings in the format key=value.
    /// </summary>
    public IReadOnlyList<string>? TargetTags { get; init; }

    /// <summary>
    /// The tags to add to objects created by the policy. Tags are strings in the format key=value. These user-defined tags are added in addition to the Amazon Web Services-added lifecycle tags.
    /// </summary>
    public IReadOnlyList<string>? TagsToAdd { get; init; }

    /// <summary>
    /// [Default policies only] Specifies the type of default policy to get. Specify one of the following: VOLUME - To get only the default policy for EBS snapshots INSTANCE - To get only the default policy for EBS-backed AMIs ALL - To get all default policies
    /// </summary>
    public DefaultPolicyType? DefaultPolicyType { get; init; }
}
