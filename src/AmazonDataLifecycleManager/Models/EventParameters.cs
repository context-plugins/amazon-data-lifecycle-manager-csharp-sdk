using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Extensions;
using AmazonDataLifecycleManager.Core.Models;

namespace AmazonDataLifecycleManager.Models;

public record EventParameters
{
    /// <summary>
    /// The type of event. Currently, only snapshot sharing events are supported.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("EventType")]
    public string EventType { get; private init; } = "shareSnapshot";

    /// <summary>
    /// The IDs of the Amazon Web Services accounts that can trigger policy by sharing snapshots with your account. The policy only runs if one of the specified Amazon Web Services accounts shares a snapshot with your account.
    /// </summary>
    [JsonPropertyName("SnapshotOwner")]
    public required IReadOnlyList<string> SnapshotOwner
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The snapshot description that can trigger the policy. The description pattern is specified using a regular expression. The policy runs only if a snapshot with a description that matches the specified pattern is shared with your account. For example, specifying ^.*Created for policy: policy-1234567890abcdef0.*$ configures the policy to run only if snapshots created by policy policy-1234567890abcdef0 are shared with your account.
    /// </summary>
    [JsonPropertyName("DescriptionRegex")]
    public required string DescriptionRegex
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventType.ValueEquals(other.EventType)
            && SnapshotOwner.ValueEquals(other.SnapshotOwner)
            && DescriptionRegex.ValueEquals(other.DescriptionRegex)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventType);
        hash.AddValue(SnapshotOwner);
        hash.AddValue(DescriptionRegex);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
