using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Represents a Photon Controller persistent disk resource.
/// </summary>
public record IoK8SApiCoreV1PhotonPersistentDiskVolumeSource
{
    /// <summary>
    /// fsType is the filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. "ext4", "xfs", "ntfs". Implicitly inferred to be "ext4" if unspecified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fsType")]
    public string? FsType { get; init; }

    /// <summary>
    /// pdID is the ID that identifies Photon Controller persistent disk
    /// </summary>
    [JsonPropertyName("pdID")]
    public required string PdId { get; init; }
}
