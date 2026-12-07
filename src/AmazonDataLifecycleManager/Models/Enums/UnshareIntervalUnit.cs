using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

/// <summary>
/// The unit of time for the automatic unsharing interval.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UnshareIntervalUnit>))]
public sealed class UnshareIntervalUnit : OpenStringEnum<UnshareIntervalUnit>
{
    private UnshareIntervalUnit(string value) : base(value)
    {
    }

    public static readonly UnshareIntervalUnit Days = new("DAYS");

    public static readonly UnshareIntervalUnit Weeks = new("WEEKS");

    public static readonly UnshareIntervalUnit Months = new("MONTHS");

    public static readonly UnshareIntervalUnit Years = new("YEARS");

    public TResult Match<TResult>(Func<TResult> onDays,
        Func<TResult> onWeeks,
        Func<TResult> onMonths,
        Func<TResult> onYears,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Days => onDays(),
            _ when this == Weeks => onWeeks(),
            _ when this == Months => onMonths(),
            _ when this == Years => onYears(),
            _ => otherwise(Value)
        };

    public void Match(Action onDays, Action onWeeks, Action onMonths, Action onYears, Action<string> otherwise)
    {
        if (this == Days) onDays();
        else if (this == Weeks) onWeeks();
        else if (this == Months) onMonths();
        else if (this == Years) onYears();
        else otherwise(Value);
    }
}
