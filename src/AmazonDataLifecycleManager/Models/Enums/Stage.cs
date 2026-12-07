using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Stage>))]
public sealed class Stage : OpenStringEnum<Stage>
{
    private Stage(string value) : base(value)
    {
    }

    public static readonly Stage Pre = new("PRE");

    public static readonly Stage Post = new("POST");

    public TResult Match<TResult>(Func<TResult> onPre, Func<TResult> onPost, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pre => onPre(),
            _ when this == Post => onPost(),
            _ => otherwise(Value)
        };

    public void Match(Action onPre, Action onPost, Action<string> otherwise)
    {
        if (this == Pre) onPre();
        else if (this == Post) onPost();
        else otherwise(Value);
    }
}
