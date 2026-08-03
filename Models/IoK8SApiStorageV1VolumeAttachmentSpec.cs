using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// VolumeAttachmentSpec is the specification of a VolumeAttachment request.
/// </summary>
public record IoK8SApiStorageV1VolumeAttachmentSpec
{
    /// <summary>
    /// attacher indicates the name of the volume driver that MUST handle this request. This is the name returned by GetPluginName().
    /// </summary>
    [JsonPropertyName("attacher")]
    public required string Attacher { get; init; }

    /// <summary>
    /// nodeName represents the node that the volume should be attached to.
    /// </summary>
    [JsonPropertyName("nodeName")]
    public required string NodeName { get; init; }

    /// <summary>
    /// VolumeAttachmentSource represents a volume that should be attached. Right now only PersistentVolumes can be attached via external attacher, in the future we may allow also inline volumes in pods. Exactly one member can be set.
    /// </summary>
    [JsonPropertyName("source")]
    public required IoK8SApiStorageV1VolumeAttachmentSource Source { get; init; }
}
