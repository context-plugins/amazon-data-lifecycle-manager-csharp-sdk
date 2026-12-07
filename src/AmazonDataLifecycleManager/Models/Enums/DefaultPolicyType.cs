using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DefaultPolicyType>))]
public sealed class DefaultPolicyType : OpenStringEnum<DefaultPolicyType>
{
    private DefaultPolicyType(string value) : base(value)
    {
    }

    public static readonly DefaultPolicyType Volume = new("VOLUME");

    public static readonly DefaultPolicyType Instance = new("INSTANCE");

    public static readonly DefaultPolicyType All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onVolume,
        Func<TResult> onInstance,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Volume => onVolume(),
            _ when this == Instance => onInstance(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onVolume, Action onInstance, Action onAll, Action<string> otherwise)
    {
        if (this == Volume) onVolume();
        else if (this == Instance) onInstance();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
