using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Extensions;
using AmazonDataLifecycleManager.Core.Models;

namespace AmazonDataLifecycleManager.Models;

public record ResourceNotFoundExceptionError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Code")]
    public string? Code { get; init; }

    /// <summary>
    /// Value is the type of resource that was not found.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public string? ResourceType { get; init; }

    /// <summary>
    /// Value is a list of resource IDs that were not found.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIds")]
    public IReadOnlyList<string>? ResourceIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResourceNotFoundExceptionError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Message.ValueEquals(other.Message)
            && Code.ValueEquals(other.Code)
            && ResourceType.ValueEquals(other.ResourceType)
            && ResourceIds.ValueEquals(other.ResourceIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Message);
        hash.AddValue(Code);
        hash.AddValue(ResourceType);
        hash.AddValue(ResourceIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
