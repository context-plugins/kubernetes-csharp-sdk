using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// VolumeStatus represents the status of a mounted volume. At most one of its members must be specified.
/// </summary>
public record IoK8SApiCoreV1VolumeStatus
{
    /// <summary>
    /// ImageVolumeStatus represents the image-based volume status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("image")]
    public IoK8SApiCoreV1ImageVolumeStatus? Image { get; init; }
}
