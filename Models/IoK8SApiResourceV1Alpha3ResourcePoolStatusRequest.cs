using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ResourcePoolStatusRequest triggers a one-time calculation of resource pool status based on the provided filters. Once status is set, the request is considered complete and will not be reprocessed. Users should delete and recreate requests to get updated information.
/// </summary>
public record IoK8SApiResourceV1Alpha3ResourcePoolStatusRequest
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
    /// ResourcePoolStatusRequestSpec defines the filters for the pool status request.
    /// </summary>
    [JsonPropertyName("spec")]
    public required IoK8SApiResourceV1Alpha3ResourcePoolStatusRequestSpec Spec { get; init; }

    /// <summary>
    /// ResourcePoolStatusRequestStatus contains the calculated pool status information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public IoK8SApiResourceV1Alpha3ResourcePoolStatusRequestStatus? Status { get; init; }
}
