using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Storage version of a specific resource.
/// </summary>
public record IoK8SApiApiserverinternalV1Alpha1StorageVersion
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
    [JsonPropertyName("metadata")]
    public required IoK8SApimachineryPkgApisMetaV1ObjectMeta Metadata { get; init; }

    /// <summary>
    /// StorageVersionSpec is an empty spec.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spec")]
    public object? Spec { get; init; }

    /// <summary>
    /// API server instances report the versions they can decode and the version they encode objects to when persisting objects in the backend.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public IoK8SApiApiserverinternalV1Alpha1StorageVersionStatus? Status { get; init; }
}
