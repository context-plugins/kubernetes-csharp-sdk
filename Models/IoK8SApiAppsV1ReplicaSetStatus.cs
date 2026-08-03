using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ReplicaSetStatus represents the current status of a ReplicaSet.
/// </summary>
public record IoK8SApiAppsV1ReplicaSetStatus
{
    /// <summary>
    /// The number of available non-terminating pods (ready for at least minReadySeconds) for this replica set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availableReplicas")]
    public int? AvailableReplicas { get; init; }

    /// <summary>
    /// Represents the latest available observations of a replica set's current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApiAppsV1ReplicaSetCondition>? Conditions { get; init; }

    /// <summary>
    /// The number of non-terminating pods that have labels matching the labels of the pod template of the replicaset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fullyLabeledReplicas")]
    public int? FullyLabeledReplicas { get; init; }

    /// <summary>
    /// ObservedGeneration reflects the generation of the most recently observed ReplicaSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("observedGeneration")]
    public long? ObservedGeneration { get; init; }

    /// <summary>
    /// The number of non-terminating pods targeted by this ReplicaSet with a Ready Condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readyReplicas")]
    public int? ReadyReplicas { get; init; }

    /// <summary>
    /// Replicas is the most recently observed number of non-terminating pods. More info: https://kubernetes.io/docs/concepts/workloads/controllers/replicaset
    /// </summary>
    [JsonPropertyName("replicas")]
    public required int Replicas { get; init; }

    /// <summary>
    /// The number of terminating pods for this replica set. Terminating pods have a non-null .metadata.deletionTimestamp and have not yet reached the Failed or Succeeded .status.phase.
    /// <para>
    /// This is a beta field and requires enabling DeploymentReplicaSetTerminatingReplicas feature (enabled by default).
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terminatingReplicas")]
    public int? TerminatingReplicas { get; init; }
}
