using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataLifecycleManager.Core.Extensions;
using AmazonDataLifecycleManager.Core.Models;
using AmazonDataLifecycleManager.Models.Enums;

namespace AmazonDataLifecycleManager.Models;

public record Script
{
    /// <summary>
    /// Indicate which scripts Amazon Data Lifecycle Manager should run on target instances. Pre scripts run before Amazon Data Lifecycle Manager initiates snapshot creation. Post scripts run after Amazon Data Lifecycle Manager initiates snapshot creation. To run a pre script only, specify PRE. In this case, Amazon Data Lifecycle Manager calls the SSM document with the pre-script parameter before initiating snapshot creation. To run a post script only, specify POST. In this case, Amazon Data Lifecycle Manager calls the SSM document with the post-script parameter after initiating snapshot creation. To
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Stages")]
    public IReadOnlyList<Stage>? Stages { get; init; }

    /// <summary>
    /// Indicates the service used to execute the pre and/or post scripts. If you are using custom SSM documents or automating application-consistent snapshots of SAP HANA workloads, specify AWS_SYSTEMS_MANAGER. If you are automating VSS Backups, omit this parameter. Default: AWS_SYSTEMS_MANAGER
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionHandlerService")]
    public ExecutionHandlerService? ExecutionHandlerService { get; init; }

    /// <summary>
    /// The SSM document that includes the pre and/or post scripts to run. If you are automating VSS backups, specify AWS_VSS_BACKUP. In this case, Amazon Data Lifecycle Manager automatically uses the AWSEC2-CreateVssSnapshot SSM document. If you are automating application-consistent snapshots for SAP HANA workloads, specify AWSSystemsManagerSAP-CreateDLMSnapshotForSAPHANA. If you are using a custom SSM document that you own, specify either the name or ARN of the SSM document. If you are using a custom SSM document that is shared with you, specify the ARN of the SSM document.
    /// </summary>
    [JsonPropertyName("ExecutionHandler")]
    public required string ExecutionHandler
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether Amazon Data Lifecycle Manager should default to crash-consistent snapshots if the pre script fails. To default to crash consistent snapshot if the pre script fails, specify true. To skip the instance for snapshot creation if the pre script fails, specify false. This parameter is supported only if you run a pre script. If you run a post script only, omit this parameter. Default: true
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecuteOperationOnScriptFailure")]
    public bool? ExecuteOperationOnScriptFailure { get; init; }

    /// <summary>
    /// Specifies a timeout period, in seconds, after which Amazon Data Lifecycle Manager fails the script run attempt if it has not completed. If a script does not complete within its timeout period, Amazon Data Lifecycle Manager fails the attempt. The timeout period applies to the pre and post scripts individually. If you are automating VSS Backups, omit this parameter. Default: 10
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionTimeout")]
    public int? ExecutionTimeout { get; init; }

    /// <summary>
    /// Specifies the number of times Amazon Data Lifecycle Manager should retry scripts that fail. If the pre script fails, Amazon Data Lifecycle Manager retries the entire snapshot creation process, including running the pre and post scripts. If the post script fails, Amazon Data Lifecycle Manager retries the post script only; in this case, the pre script will have completed and the snapshot might have been created. If you do not want Amazon Data Lifecycle Manager to retry failed scripts, specify 0. Default: 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumRetryCount")]
    public int? MaximumRetryCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Script? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Stages.ValueEquals(other.Stages)
            && ExecutionHandlerService.ValueEquals(other.ExecutionHandlerService)
            && ExecutionHandler.ValueEquals(other.ExecutionHandler)
            && ExecuteOperationOnScriptFailure.ValueEquals(other.ExecuteOperationOnScriptFailure)
            && ExecutionTimeout.ValueEquals(other.ExecutionTimeout)
            && MaximumRetryCount.ValueEquals(other.MaximumRetryCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Stages);
        hash.AddValue(ExecutionHandlerService);
        hash.AddValue(ExecutionHandler);
        hash.AddValue(ExecuteOperationOnScriptFailure);
        hash.AddValue(ExecutionTimeout);
        hash.AddValue(MaximumRetryCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
