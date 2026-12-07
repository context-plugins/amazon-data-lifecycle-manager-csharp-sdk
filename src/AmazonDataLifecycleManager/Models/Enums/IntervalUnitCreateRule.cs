using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

/// <summary>
/// The interval unit.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IntervalUnitCreateRule>))]
public sealed class IntervalUnitCreateRule : OpenStringEnum<IntervalUnitCreateRule>
{
    private IntervalUnitCreateRule(string value) : base(value)
    {
    }

    public static readonly IntervalUnitCreateRule Hours = new("HOURS");

    public TResult Match<TResult>(Func<TResult> onHours, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hours => onHours(),
            _ => otherwise(Value)
        };

    public void Match(Action onHours, Action<string> otherwise)
    {
        if (this == Hours) onHours();
        else otherwise(Value);
    }
}
