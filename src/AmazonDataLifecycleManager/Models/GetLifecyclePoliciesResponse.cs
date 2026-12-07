using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Extensions;
using AmazonDataLifecycleManager.Core.Models;

namespace AmazonDataLifecycleManager.Models;

public record GetLifecyclePoliciesResponse
{
    /// <summary>
    /// Summary information about the lifecycle policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Policies")]
    public IReadOnlyList<LifecyclePolicySummary>? Policies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetLifecyclePoliciesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Policies.ValueEquals(other.Policies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Policies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
