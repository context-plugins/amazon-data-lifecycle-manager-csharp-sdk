using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

/// <summary>
/// The unit of time in which to measure the Interval. For example, to deprecate a cross-Region AMI copy after 3 months, specify Interval=3 and IntervalUnit=MONTHS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IntervalUnitCrossRegionCopyDeprecateRule>))]
public sealed class IntervalUnitCrossRegionCopyDeprecateRule : OpenStringEnum<IntervalUnitCrossRegionCopyDeprecateRule>
{
    private IntervalUnitCrossRegionCopyDeprecateRule(string value) : base(value)
    {
    }

    public static readonly IntervalUnitCrossRegionCopyDeprecateRule Days = new("DAYS");

    public static readonly IntervalUnitCrossRegionCopyDeprecateRule Weeks = new("WEEKS");

    public static readonly IntervalUnitCrossRegionCopyDeprecateRule Months = new("MONTHS");

    public static readonly IntervalUnitCrossRegionCopyDeprecateRule Years = new("YEARS");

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
