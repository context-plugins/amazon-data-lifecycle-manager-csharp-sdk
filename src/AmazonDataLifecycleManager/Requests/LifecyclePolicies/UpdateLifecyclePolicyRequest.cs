using AmazonDataLifecycleManager.Models;

namespace AmazonDataLifecycleManager.Requests.LifecyclePolicies;

/// <summary>
/// The inputs of the UpdateLifecyclePolicy operation.
/// </summary>
public sealed record UpdateLifecyclePolicyRequest
{
    /// <summary>
    /// The identifier of the lifecycle policy.
    /// </summary>
    public required string PolicyId { get; init; }

    public PoliciesRequestUpdateLifecyclePolicy? Body { get; init; }
}
