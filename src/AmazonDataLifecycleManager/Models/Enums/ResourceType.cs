using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ResourceType>))]
public sealed class ResourceType : OpenStringEnum<ResourceType>
{
    private ResourceType(string value) : base(value)
    {
    }

    public static readonly ResourceType Volume = new("VOLUME");

    public static readonly ResourceType Instance = new("INSTANCE");

    public TResult Match<TResult>(Func<TResult> onVolume, Func<TResult> onInstance, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Volume => onVolume(),
            _ when this == Instance => onInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onVolume, Action onInstance, Action<string> otherwise)
    {
        if (this == Volume) onVolume();
        else if (this == Instance) onInstance();
        else otherwise(Value);
    }
}
