using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// StatefulSetStatus represents the current state of a StatefulSet.
/// </summary>
public record IoK8SApiAppsV1StatefulSetStatus
{
    /// <summary>
    /// Total number of available pods (ready for at least minReadySeconds) targeted by this statefulset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availableReplicas")]
    public int? AvailableReplicas { get; init; }

    /// <summary>
    /// collisionCount is the count of hash collisions for the StatefulSet. The StatefulSet controller uses this field as a collision avoidance mechanism when it needs to create the name for the newest ControllerRevision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collisionCount")]
    public int? CollisionCount { get; init; }

    /// <summary>
    /// Represents the latest available observations of a statefulset's current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApiAppsV1StatefulSetCondition>? Conditions { get; init; }

    /// <summary>
    /// currentReplicas is the number of Pods created by the StatefulSet controller from the StatefulSet version indicated by currentRevision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentReplicas")]
    public int? CurrentReplicas { get; init; }

    /// <summary>
    /// currentRevision, if not empty, indicates the version of the StatefulSet used to generate Pods in the sequence [0,currentReplicas).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentRevision")]
    public string? CurrentRevision { get; init; }

    /// <summary>
    /// observedGeneration is the most recent generation observed for this StatefulSet. It corresponds to the StatefulSet's generation, which is updated on mutation by the API Server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("observedGeneration")]
    public long? ObservedGeneration { get; init; }

    /// <summary>
    /// readyReplicas is the number of pods created for this StatefulSet with a Ready Condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readyReplicas")]
    public int? ReadyReplicas { get; init; }

    /// <summary>
    /// replicas is the number of Pods created by the StatefulSet controller.
    /// </summary>
    [JsonPropertyName("replicas")]
    public required int Replicas { get; init; }

    /// <summary>
    /// updateRevision, if not empty, indicates the version of the StatefulSet used to generate Pods in the sequence [replicas-updatedReplicas,replicas)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateRevision")]
    public string? UpdateRevision { get; init; }

    /// <summary>
    /// updatedReplicas is the number of Pods created by the StatefulSet controller from the StatefulSet version indicated by updateRevision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedReplicas")]
    public int? UpdatedReplicas { get; init; }
}
