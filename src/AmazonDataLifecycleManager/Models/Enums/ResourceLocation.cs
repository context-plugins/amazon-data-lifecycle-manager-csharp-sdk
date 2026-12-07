using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ResourceLocation>))]
public sealed class ResourceLocation : OpenStringEnum<ResourceLocation>
{
    private ResourceLocation(string value) : base(value)
    {
    }

    public static readonly ResourceLocation Cloud = new("CLOUD");

    public static readonly ResourceLocation Outpost = new("OUTPOST");

    public static readonly ResourceLocation LocalZone = new("LOCAL_ZONE");

    public TResult Match<TResult>(Func<TResult> onCloud,
        Func<TResult> onOutpost,
        Func<TResult> onLocalZone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cloud => onCloud(),
            _ when this == Outpost => onOutpost(),
            _ when this == LocalZone => onLocalZone(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloud, Action onOutpost, Action onLocalZone, Action<string> otherwise)
    {
        if (this == Cloud) onCloud();
        else if (this == Outpost) onOutpost();
        else if (this == LocalZone) onLocalZone();
        else otherwise(Value);
    }
}
