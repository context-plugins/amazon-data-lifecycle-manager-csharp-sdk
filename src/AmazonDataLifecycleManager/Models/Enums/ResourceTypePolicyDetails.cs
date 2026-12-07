using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

/// <summary>
/// [Default policies only] Specify the type of default policy to create. To create a default policy for EBS snapshots, that creates snapshots of all volumes in the Region that do not have recent backups, specify VOLUME. To create a default policy for EBS-backed AMIs, that creates EBS-backed AMIs from all instances in the Region that do not have recent backups, specify INSTANCE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypePolicyDetails>))]
public sealed class ResourceTypePolicyDetails : OpenStringEnum<ResourceTypePolicyDetails>
{
    private ResourceTypePolicyDetails(string value) : base(value)
    {
    }

    public static readonly ResourceTypePolicyDetails Volume = new("VOLUME");

    public static readonly ResourceTypePolicyDetails Instance = new("INSTANCE");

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
