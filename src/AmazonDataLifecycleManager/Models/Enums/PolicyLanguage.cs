using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

/// <summary>
/// The type of policy to create. Specify one of the following: SIMPLIFIED To create a default policy. STANDARD To create a custom policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyLanguage>))]
public sealed class PolicyLanguage : OpenStringEnum<PolicyLanguage>
{
    private PolicyLanguage(string value) : base(value)
    {
    }

    public static readonly PolicyLanguage Simplified = new("SIMPLIFIED");

    public static readonly PolicyLanguage Standard = new("STANDARD");

    public TResult Match<TResult>(Func<TResult> onSimplified,
        Func<TResult> onStandard,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Simplified => onSimplified(),
            _ when this == Standard => onStandard(),
            _ => otherwise(Value)
        };

    public void Match(Action onSimplified, Action onStandard, Action<string> otherwise)
    {
        if (this == Simplified) onSimplified();
        else if (this == Standard) onStandard();
        else otherwise(Value);
    }
}
