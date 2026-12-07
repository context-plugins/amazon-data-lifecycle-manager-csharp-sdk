using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Extensions;
using AmazonDataLifecycleManager.Core.Models;

namespace AmazonDataLifecycleManager.Models;

public record InvalidRequestExceptionError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Code")]
    public string? Code { get; init; }

    /// <summary>
    /// The request omitted one or more required parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequiredParameters")]
    public IReadOnlyList<string>? RequiredParameters { get; init; }

    /// <summary>
    /// The request included parameters that cannot be provided together.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MutuallyExclusiveParameters")]
    public IReadOnlyList<string>? MutuallyExclusiveParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InvalidRequestExceptionError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Message.ValueEquals(other.Message)
            && Code.ValueEquals(other.Code)
            && RequiredParameters.ValueEquals(other.RequiredParameters)
            && MutuallyExclusiveParameters.ValueEquals(other.MutuallyExclusiveParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Message);
        hash.AddValue(Code);
        hash.AddValue(RequiredParameters);
        hash.AddValue(MutuallyExclusiveParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
