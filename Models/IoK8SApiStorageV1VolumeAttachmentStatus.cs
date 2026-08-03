using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// VolumeAttachmentStatus is the status of a VolumeAttachment request.
/// </summary>
public record IoK8SApiStorageV1VolumeAttachmentStatus
{
    /// <summary>
    /// VolumeError captures an error encountered during a volume operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachError")]
    public IoK8SApiStorageV1VolumeError? AttachError { get; init; }

    /// <summary>
    /// attached indicates the volume is successfully attached. This field must only be set by the entity completing the attach operation, i.e. the external-attacher.
    /// </summary>
    [JsonPropertyName("attached")]
    public required bool Attached { get; init; }

    /// <summary>
    /// attachmentMetadata is populated with any information returned by the attach operation, upon successful attach, that must be passed into subsequent WaitForAttach or Mount calls. This field must only be set by the entity completing the attach operation, i.e. the external-attacher.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachmentMetadata")]
    public IReadOnlyDictionary<string, string>? AttachmentMetadata { get; init; }

    /// <summary>
    /// VolumeError captures an error encountered during a volume operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detachError")]
    public IoK8SApiStorageV1VolumeError? DetachError { get; init; }
}
