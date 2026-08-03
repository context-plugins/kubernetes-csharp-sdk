using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ResourceClaimTemplateSpec contains the metadata and fields for a ResourceClaim.
/// </summary>
public record IoK8SApiResourceV1Beta2ResourceClaimTemplateSpec
{
    /// <summary>
    /// ObjectMeta is metadata that all persisted resources must have, which includes all objects users must create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IoK8SApimachineryPkgApisMetaV1ObjectMeta? Metadata { get; init; }

    /// <summary>
    /// ResourceClaimSpec defines what is being requested in a ResourceClaim and how to configure it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spec")]
    public IoK8SApiResourceV1Beta2ResourceClaimSpec? Spec { get; init; }
}
