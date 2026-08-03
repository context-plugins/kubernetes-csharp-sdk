using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// volumeDevice describes a mapping of a raw block device within a container.
/// </summary>
public record IoK8SApiCoreV1VolumeDevice
{
    /// <summary>
    /// devicePath is the path inside of the container that the device will be mapped to.
    /// </summary>
    [JsonPropertyName("devicePath")]
    public required string DevicePath { get; init; }

    /// <summary>
    /// name must match the name of a persistentVolumeClaim in the pod
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
