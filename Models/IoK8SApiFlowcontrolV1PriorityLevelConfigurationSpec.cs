using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PriorityLevelConfigurationSpec specifies the configuration of a priority level.
/// </summary>
public record IoK8SApiFlowcontrolV1PriorityLevelConfigurationSpec
{
    /// <summary>
    /// ExemptPriorityLevelConfiguration describes the configurable aspects of the handling of exempt requests. In the mandatory exempt configuration object the values in the fields here can be modified by authorized users, unlike the rest of the <c>spec</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exempt")]
    public IoK8SApiFlowcontrolV1ExemptPriorityLevelConfiguration? Exempt { get; init; }

    /// <summary>
    /// LimitedPriorityLevelConfiguration specifies how to handle requests that are subject to limits. It addresses two issues:
    ///   - How are requests for this priority level limited?
    ///   - What should be done with requests that exceed the limit?
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limited")]
    public IoK8SApiFlowcontrolV1LimitedPriorityLevelConfiguration? Limited { get; init; }

    /// <summary>
    /// <c>type</c> indicates whether this priority level is subject to limitation on request execution.  A value of <c>"Exempt"</c> means that requests of this priority level are not subject to a limit (and thus are never queued) and do not detract from the capacity made available to other priority levels.  A value of <c>"Limited"</c> means that (a) requests of this priority level _are_ subject to limits and (b) some of the server's limited capacity is made available exclusively to this priority level. Required.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
