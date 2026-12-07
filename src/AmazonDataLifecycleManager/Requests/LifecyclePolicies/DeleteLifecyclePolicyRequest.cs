namespace AmazonDataLifecycleManager.Requests.LifecyclePolicies;

/// <summary>
/// The inputs of the DeleteLifecyclePolicy operation.
/// </summary>
public sealed record DeleteLifecyclePolicyRequest
{
    /// <summary>
    /// The identifier of the lifecycle policy.
    /// </summary>
    public required string PolicyId { get; init; }
}
