using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

/// <summary>
/// The desired activation state of the lifecycle policy after creation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatePoliciesRequestUpdateLifecyclePolicy>))]
public sealed class StatePoliciesRequestUpdateLifecyclePolicy : OpenStringEnum<StatePoliciesRequestUpdateLifecyclePolicy>
{
    private StatePoliciesRequestUpdateLifecyclePolicy(string value) : base(value)
    {
    }

    public static readonly StatePoliciesRequestUpdateLifecyclePolicy Enabled = new("ENABLED");

    public static readonly StatePoliciesRequestUpdateLifecyclePolicy Disabled = new("DISABLED");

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
