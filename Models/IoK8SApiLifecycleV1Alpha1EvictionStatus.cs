using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EvictionStatus represents the last observed status of the eviction request.
/// </summary>
public record IoK8SApiLifecycleV1Alpha1EvictionStatus
{
    /// <summary>
    /// conditions contain information about the eviction request.
    /// <para>
    /// Eviction specific conditions are: TargetEvicted or Failed (managed by evictionrequest-controller). - Failed means that the eviction request is no longer being processed
    ///   by any eviction responder. This can happen if the request is canceled or if no responder
    ///   managed to evict the target (e.g. terminate or delete a pod).
    /// - TargetEvicted means that the target has been evicted (e.g. a pod has been terminated or deleted).
    /// </para>
    /// <para>
    /// 	The maximum length of the conditions list is 100.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApimachineryPkgApisMetaV1Condition>? Conditions { get; init; }

    /// <summary>
    /// observedGeneration is Eviction's .metadata.generation observed by the evictionrequest-controller. The observed generation value cannot be negative and can only be incremented. The minimum value is 1. This field is managed by evictionrequest-controller.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("observedGeneration")]
    public long? ObservedGeneration { get; init; }

    /// <summary>
    /// requesters allow you to identify the entities, that requested the eviction of the target. If all the requesters withdraw their eviction intent, the eviction will be canceled.
    /// <para>
    /// The maximum length of the requesters list is 100. If this limit is exceeded, requesters with Withdrawn intent should be dropped first.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requesters")]
    public IReadOnlyList<IoK8SApiLifecycleV1Alpha1Requester>? Requesters { get; init; }

    /// <summary>
    /// responders represents the eviction process status of each declared responder.
    /// <para>
    /// The responder list should be the same length and have the same .name fields as .status.targetResponders. Only responders with .name that have Active state in .targetResponders[].state should be updated and can be mutated. First initialization of the list is allowed.
    /// </para>
    /// <para>
    /// Each ResponderStatus is initialized by evictionrequest-controller and then managed by the designated responder.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responders")]
    public IReadOnlyList<IoK8SApiLifecycleV1Alpha1ResponderStatus>? Responders { get; init; }

    /// <summary>
    /// targetResponders reference responders that should eventually respond to this eviction to help with the graceful eviction of a target. These responders are selected sequentially, according to their specified priority by setting the Active state to the TargetResponder .state field. The maximum number of active responders allowed is 1. Eventually each responder can end up in an Interrupted, Canceled or, Completed state. Responders should observe these states in order to navigate their lifecycle.
    /// <para>
    /// If the target is a pod, the field is populated from Pod's .spec.evictionResponders. Default responders may be added to the list according to the target.
    /// </para>
    /// <para>
    /// Default responders: - imperative-eviction.k8s.io/evictor responder with a priority of 100 is added to the list if the
    ///   target is a pod. It will call the imperative Eviction API (pods/&lt;name&gt;/eviction subresource).
    ///   This call may not succeed due to PodDisruptionBudgets, which may block the pod termination.
    ///   It will update the responder message and try again with a backoff.
    /// </para>
    /// <para>
    /// The maximum length of the responders list is 11. The length and keys of the list cannot change once set. This field is managed by evictionrequest-controller.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetResponders")]
    public IReadOnlyList<IoK8SApiLifecycleV1Alpha1TargetResponder>? TargetResponders { get; init; }
}
