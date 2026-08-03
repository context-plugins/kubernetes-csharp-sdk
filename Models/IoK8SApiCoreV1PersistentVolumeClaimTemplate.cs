using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PersistentVolumeClaimTemplate is used to produce PersistentVolumeClaim objects as part of an EphemeralVolumeSource.
/// </summary>
public record IoK8SApiCoreV1PersistentVolumeClaimTemplate
{
    /// <summary>
    /// ObjectMeta is metadata that all persisted resources must have, which includes all objects users must create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IoK8SApimachineryPkgApisMetaV1ObjectMeta? Metadata { get; init; }

    /// <summary>
    /// PersistentVolumeClaimSpec describes the common attributes of storage devices and allows a Source for provider-specific attributes
    /// </summary>
    [JsonPropertyName("spec")]
    public required IoK8SApiCoreV1PersistentVolumeClaimSpec Spec { get; init; }
}
