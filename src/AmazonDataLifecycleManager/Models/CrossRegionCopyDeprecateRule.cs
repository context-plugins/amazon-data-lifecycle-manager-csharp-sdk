using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Models;
using AmazonDataLifecycleManager.Models.Enums;

namespace AmazonDataLifecycleManager.Models;

public record CrossRegionCopyDeprecateRule
{
    /// <summary>
    /// The period after which to deprecate the cross-Region AMI copies. The period must be less than or equal to the cross-Region AMI copy retention period, and it can't be greater than 10 years. This is equivalent to 120 months, 520 weeks, or 3650 days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Interval")]
    public int? Interval { get; init; }

    /// <summary>
    /// The unit of time in which to measure the Interval. For example, to deprecate a cross-Region AMI copy after 3 months, specify Interval=3 and IntervalUnit=MONTHS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntervalUnit")]
    public IntervalUnitCrossRegionCopyDeprecateRule? IntervalUnit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
