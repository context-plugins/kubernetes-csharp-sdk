using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeploymentStatus is the most recently observed status of the Deployment.
/// </summary>
public record IoK8SApiAppsV1DeploymentStatus
{
    /// <summary>
    /// Total number of available non-terminating pods (ready for at least minReadySeconds) targeted by this deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availableReplicas")]
    public int? AvailableReplicas { get; init; }

    /// <summary>
    /// Count of hash collisions for the Deployment. The Deployment controller uses this field as a collision avoidance mechanism when it needs to create the name for the newest ReplicaSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collisionCount")]
    public int? CollisionCount { get; init; }

    /// <summary>
    /// Represents the latest available observations of a deployment's current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApiAppsV1DeploymentCondition>? Conditions { get; init; }

    /// <summary>
    /// The generation observed by the deployment controller.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("observedGeneration")]
    public long? ObservedGeneration { get; init; }

    /// <summary>
    /// Total number of non-terminating pods targeted by this Deployment with a Ready Condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readyReplicas")]
    public int? ReadyReplicas { get; init; }

    /// <summary>
    /// Total number of non-terminating pods targeted by this deployment (their labels match the selector).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicas")]
    public int? Replicas { get; init; }

    /// <summary>
    /// Total number of terminating pods targeted by this deployment. Terminating pods have a non-null .metadata.deletionTimestamp and have not yet reached the Failed or Succeeded .status.phase.
    /// <para>
    /// This is a beta field and requires enabling DeploymentReplicaSetTerminatingReplicas feature (enabled by default).
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terminatingReplicas")]
    public int? TerminatingReplicas { get; init; }

    /// <summary>
    /// Total number of unavailable pods targeted by this deployment. This is the total number of pods that are still required for the deployment to have 100% available capacity. They may either be pods that are running but not yet available or pods that still have not been created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unavailableReplicas")]
    public int? UnavailableReplicas { get; init; }

    /// <summary>
    /// Total number of non-terminating pods targeted by this deployment that have the desired template spec.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedReplicas")]
    public int? UpdatedReplicas { get; init; }
}
