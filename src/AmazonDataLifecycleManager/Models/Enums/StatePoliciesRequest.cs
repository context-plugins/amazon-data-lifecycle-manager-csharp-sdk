using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

/// <summary>
/// The activation state of the lifecycle policy after creation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatePoliciesRequest>))]
public sealed class StatePoliciesRequest : OpenStringEnum<StatePoliciesRequest>
{
    private StatePoliciesRequest(string value) : base(value)
    {
    }

    public static readonly StatePoliciesRequest Enabled = new("ENABLED");

    public static readonly StatePoliciesRequest Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
