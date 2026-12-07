using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StateGetLifecyclePolicies>))]
public sealed class StateGetLifecyclePolicies : OpenStringEnum<StateGetLifecyclePolicies>
{
    private StateGetLifecyclePolicies(string value) : base(value)
    {
    }

    public static readonly StateGetLifecyclePolicies Enabled = new("ENABLED");

    public static readonly StateGetLifecyclePolicies Disabled = new("DISABLED");

    public static readonly StateGetLifecyclePolicies Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action onError, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
