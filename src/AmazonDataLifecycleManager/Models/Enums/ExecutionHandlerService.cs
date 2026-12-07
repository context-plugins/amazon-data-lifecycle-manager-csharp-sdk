using System;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Enum;

namespace AmazonDataLifecycleManager.Models.Enums;

/// <summary>
/// Indicates the service used to execute the pre and/or post scripts. If you are using custom SSM documents or automating application-consistent snapshots of SAP HANA workloads, specify AWS_SYSTEMS_MANAGER. If you are automating VSS Backups, omit this parameter. Default: AWS_SYSTEMS_MANAGER
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutionHandlerService>))]
public sealed class ExecutionHandlerService : OpenStringEnum<ExecutionHandlerService>
{
    private ExecutionHandlerService(string value) : base(value)
    {
    }

    public static readonly ExecutionHandlerService AwsSystemsManager = new("AWS_SYSTEMS_MANAGER");

    public TResult Match<TResult>(Func<TResult> onAwsSystemsManager, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsSystemsManager => onAwsSystemsManager(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsSystemsManager, Action<string> otherwise)
    {
        if (this == AwsSystemsManager) onAwsSystemsManager();
        else otherwise(Value);
    }
}
