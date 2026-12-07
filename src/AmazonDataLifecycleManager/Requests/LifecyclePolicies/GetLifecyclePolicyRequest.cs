namespace AmazonDataLifecycleManager.Requests.LifecyclePolicies;

/// <summary>
/// The inputs of the GetLifecyclePolicy operation.
/// </summary>
public sealed record GetLifecyclePolicyRequest
{
    /// <summary>
    /// The identifier of the lifecycle policy.
    /// </summary>
    public required string PolicyId { get; init; }
}
