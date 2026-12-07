using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Models;

namespace AmazonDataLifecycleManager.Models;

public record CrossRegionCopyAction
{
    /// <summary>
    /// The target Region.
    /// </summary>
    [JsonPropertyName("Target")]
    public required string Target
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("EncryptionConfiguration")]
    public required EncryptionConfiguration EncryptionConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetainRule")]
    public CrossRegionCopyRetainRule? RetainRule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
