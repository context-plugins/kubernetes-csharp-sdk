using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DaemonSetStatus represents the current status of a daemon set.
/// </summary>
public record IoK8SApiAppsV1DaemonSetStatus
{
    /// <summary>
    /// Count of hash collisions for the DaemonSet. The DaemonSet controller uses this field as a collision avoidance mechanism when it needs to create the name for the newest ControllerRevision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collisionCount")]
    public int? CollisionCount { get; init; }

    /// <summary>
    /// Represents the latest available observations of a DaemonSet's current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApiAppsV1DaemonSetCondition>? Conditions { get; init; }

    /// <summary>
    /// The number of nodes that are running at least 1 daemon pod and are supposed to run the daemon pod. More info: https://kubernetes.io/docs/concepts/workloads/controllers/daemonset/
    /// </summary>
    [JsonPropertyName("currentNumberScheduled")]
    public required int CurrentNumberScheduled { get; init; }

    /// <summary>
    /// The total number of nodes that should be running the daemon pod (including nodes correctly running the daemon pod). More info: https://kubernetes.io/docs/concepts/workloads/controllers/daemonset/
    /// </summary>
    [JsonPropertyName("desiredNumberScheduled")]
    public required int DesiredNumberScheduled { get; init; }

    /// <summary>
    /// The number of nodes that should be running the daemon pod and have one or more of the daemon pod running and available (ready for at least spec.minReadySeconds)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberAvailable")]
    public int? NumberAvailable { get; init; }

    /// <summary>
    /// The number of nodes that are running the daemon pod, but are not supposed to run the daemon pod. More info: https://kubernetes.io/docs/concepts/workloads/controllers/daemonset/
    /// </summary>
    [JsonPropertyName("numberMisscheduled")]
    public required int NumberMisscheduled { get; init; }

    /// <summary>
    /// numberReady is the number of nodes that should be running the daemon pod and have one or more of the daemon pod running with a Ready Condition.
    /// </summary>
    [JsonPropertyName("numberReady")]
    public required int NumberReady { get; init; }

    /// <summary>
    /// The number of nodes that should be running the daemon pod and have none of the daemon pod running and available (ready for at least spec.minReadySeconds)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberUnavailable")]
    public int? NumberUnavailable { get; init; }

    /// <summary>
    /// The most recent generation observed by the daemon set controller.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("observedGeneration")]
    public long? ObservedGeneration { get; init; }

    /// <summary>
    /// The total number of nodes that are running updated daemon pod
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedNumberScheduled")]
    public int? UpdatedNumberScheduled { get; init; }
}
