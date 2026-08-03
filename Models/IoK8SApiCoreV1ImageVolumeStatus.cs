using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ImageVolumeStatus represents the image-based volume status.
/// </summary>
public record IoK8SApiCoreV1ImageVolumeStatus
{
    /// <summary>
    /// ImageRef is the digest of the image used for this volume. It should have a value that's similar to the pod's status.containerStatuses[i].imageID. The ImageRef length should not exceed 256 characters.
    /// </summary>
    [JsonPropertyName("imageRef")]
    public required string ImageRef { get; init; }
}
