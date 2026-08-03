using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EvictionRequest defines a request that should ideally result in a graceful eviction of a .spec.target (e.g. termination of a pod).
/// <para>
/// The evictionrequest-controller observes intents of all EvictionRequests and transforms them into Evictions.
///   - .spec.requester is set as a label on the Eviction for easier lookup.
///   - Each target can have a set of responders assigned to it. Eviction objects are observed by
///     these responders, who implement the eviction logic and update the Eviction's status with
///     progress.
/// </para>
/// <para>
/// There is many-to-many relationship between EvictionRequests and Evictions in general. And many-to-one if the target is a  pod.
/// </para>
/// <para>
/// If all requesters withdraw their eviction intent for a common target, the eviction will be canceled. Deleting an EvictionRequest also counts as a withdrawal. Once all EvictionRequest of a target are removed, the corresponding Evictions are eventually garbage collected.
/// </para>
/// </summary>
public record IoK8SApiLifecycleV1Alpha1EvictionRequest
{
    /// <summary>
    /// APIVersion defines the versioned schema of this representation of an object. Servers should convert recognized schemas to the latest internal value, and may reject unrecognized values. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#resources
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiVersion")]
    public string? ApiVersion { get; init; }

    /// <summary>
    /// Kind is a string value representing the REST resource this object represents. Servers may infer this from the endpoint the client submits requests to. Cannot be updated. In CamelCase. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kind")]
    public string? Kind { get; init; }

    /// <summary>
    /// ObjectMeta is metadata that all persisted resources must have, which includes all objects users must create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IoK8SApimachineryPkgApisMetaV1ObjectMeta? Metadata { get; init; }

    /// <summary>
    /// EvictionRequestSpec is a specification of an EvictionRequest.
    /// </summary>
    [JsonPropertyName("spec")]
    public required IoK8SApiLifecycleV1Alpha1EvictionRequestSpec Spec { get; init; }

    /// <summary>
    /// EvictionRequestStatus represents the last observed status of the eviction request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public IoK8SApiLifecycleV1Alpha1EvictionRequestStatus? Status { get; init; }
}
