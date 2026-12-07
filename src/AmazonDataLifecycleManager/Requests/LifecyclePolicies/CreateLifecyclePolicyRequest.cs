using AmazonDataLifecycleManager.Models;

namespace AmazonDataLifecycleManager.Requests.LifecyclePolicies;

/// <summary>
/// The inputs of the CreateLifecyclePolicy operation.
/// </summary>
public sealed record CreateLifecyclePolicyRequest
{
    public PoliciesRequest? Body { get; init; }
}
