using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ReplicationControllerStatus represents the current status of a replication controller.
/// </summary>
public record IoK8SApiCoreV1ReplicationControllerStatus
{
    /// <summary>
    /// The number of available replicas (ready for at least minReadySeconds) for this replication controller.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availableReplicas")]
    public int? AvailableReplicas { get; init; }

    /// <summary>
    /// Represents the latest available observations of a replication controller's current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApiCoreV1ReplicationControllerCondition>? Conditions { get; init; }

    /// <summary>
    /// The number of pods that have labels matching the labels of the pod template of the replication controller.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fullyLabeledReplicas")]
    public int? FullyLabeledReplicas { get; init; }

    /// <summary>
    /// ObservedGeneration reflects the generation of the most recently observed replication controller.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("observedGeneration")]
    public long? ObservedGeneration { get; init; }

    /// <summary>
    /// The number of ready replicas for this replication controller.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readyReplicas")]
    public int? ReadyReplicas { get; init; }

    /// <summary>
    /// Replicas is the most recently observed number of replicas. More info: https://kubernetes.io/docs/concepts/workloads/controllers/replicationcontroller#what-is-a-replicationcontroller
    /// </summary>
    [JsonPropertyName("replicas")]
    public required int Replicas { get; init; }
}
