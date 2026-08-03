using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// AttachedVolume describes a volume attached to a node
/// </summary>
public record IoK8SApiCoreV1AttachedVolume
{
    /// <summary>
    /// DevicePath represents the device path where the volume should be available
    /// </summary>
    [JsonPropertyName("devicePath")]
    public required string DevicePath { get; init; }

    /// <summary>
    /// Name of the attached volume
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
