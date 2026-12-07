using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

/// <summary>
/// [Custom snapshot policies only] Specifies the destination for snapshots created by the policy. The allowed destinations depend on the location of the targeted resources. If the policy targets resources in a Region, then you must create snapshots in the same Region as the source resource. If the policy targets resources in a Local Zone, you can create snapshots in the same Local Zone or in its parent Region. If the policy targets resources on an Outpost, then you can create snapshots on the same Outpost or in its parent Region. Specify one of the following values: To create snapshots in the sam
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Location>))]
public sealed class Location : OpenStringEnum<Location>
{
    private Location(string value) : base(value)
    {
    }

    public static readonly Location Cloud = new("CLOUD");

    public static readonly Location OutpostLocal = new("OUTPOST_LOCAL");

    public static readonly Location LocalZone = new("LOCAL_ZONE");

    public TResult Match<TResult>(Func<TResult> onCloud,
        Func<TResult> onOutpostLocal,
        Func<TResult> onLocalZone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cloud => onCloud(),
            _ when this == OutpostLocal => onOutpostLocal(),
            _ when this == LocalZone => onLocalZone(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloud, Action onOutpostLocal, Action onLocalZone, Action<string> otherwise)
    {
        if (this == Cloud) onCloud();
        else if (this == OutpostLocal) onOutpostLocal();
        else if (this == LocalZone) onLocalZone();
        else otherwise(Value);
    }
}
