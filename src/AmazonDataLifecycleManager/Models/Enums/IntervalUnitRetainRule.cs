using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

/// <summary>
/// The unit of time for time-based retention. For example, to retain snapshots for 3 months, specify Interval=3 and IntervalUnit=MONTHS. Once the snapshot has been retained for 3 months, it is deleted, or it is moved to the archive tier if you have specified an ArchiveRule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IntervalUnitRetainRule>))]
public sealed class IntervalUnitRetainRule : OpenStringEnum<IntervalUnitRetainRule>
{
    private IntervalUnitRetainRule(string value) : base(value)
    {
    }

    public static readonly IntervalUnitRetainRule Days = new("DAYS");

    public static readonly IntervalUnitRetainRule Weeks = new("WEEKS");

    public static readonly IntervalUnitRetainRule Months = new("MONTHS");

    public static readonly IntervalUnitRetainRule Years = new("YEARS");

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
