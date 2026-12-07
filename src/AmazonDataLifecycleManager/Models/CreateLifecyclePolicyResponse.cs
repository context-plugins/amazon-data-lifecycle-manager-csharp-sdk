using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Models;

namespace AmazonDataLifecycleManager.Models;

public record CreateLifecyclePolicyResponse
{
    /// <summary>
    /// The identifier of the lifecycle policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyId")]
    public string? PolicyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
