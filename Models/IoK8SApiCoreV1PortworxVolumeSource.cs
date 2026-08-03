using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PortworxVolumeSource represents a Portworx volume resource.
/// </summary>
public record IoK8SApiCoreV1PortworxVolumeSource
{
    /// <summary>
    /// fSType represents the filesystem type to mount Must be a filesystem type supported by the host operating system. Ex. "ext4", "xfs". Implicitly inferred to be "ext4" if unspecified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fsType")]
    public string? FsType { get; init; }

    /// <summary>
    /// readOnly defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }

    /// <summary>
    /// volumeID uniquely identifies a Portworx volume
    /// </summary>
    [JsonPropertyName("volumeID")]
    public required string VolumeId { get; init; }
}
