using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Models;

namespace AmazonDataLifecycleManager.Models;

public record ArchiveRule
{
    [JsonPropertyName("RetainRule")]
    public required ArchiveRetainRule RetainRule
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
