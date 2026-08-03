using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Represents an ephemeral volume that is handled by a normal storage driver.
/// </summary>
public record IoK8SApiCoreV1EphemeralVolumeSource
{
    /// <summary>
    /// PersistentVolumeClaimTemplate is used to produce PersistentVolumeClaim objects as part of an EphemeralVolumeSource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeClaimTemplate")]
    public IoK8SApiCoreV1PersistentVolumeClaimTemplate? VolumeClaimTemplate { get; init; }
}
