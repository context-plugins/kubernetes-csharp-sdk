using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// VolumeAttachmentSource represents a volume that should be attached. Right now only PersistentVolumes can be attached via external attacher, in the future we may allow also inline volumes in pods. Exactly one member can be set.
/// </summary>
public record IoK8SApiStorageV1VolumeAttachmentSource
{
    /// <summary>
    /// PersistentVolumeSpec is the specification of a persistent volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inlineVolumeSpec")]
    public IoK8SApiCoreV1PersistentVolumeSpec? InlineVolumeSpec { get; init; }

    /// <summary>
    /// persistentVolumeName represents the name of the persistent volume to attach.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("persistentVolumeName")]
    public string? PersistentVolumeName { get; init; }
}
