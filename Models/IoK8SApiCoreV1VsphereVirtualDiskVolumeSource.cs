using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Represents a vSphere volume resource.
/// </summary>
public record IoK8SApiCoreV1VsphereVirtualDiskVolumeSource
{
    /// <summary>
    /// fsType is filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. "ext4", "xfs", "ntfs". Implicitly inferred to be "ext4" if unspecified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fsType")]
    public string? FsType { get; init; }

    /// <summary>
    /// storagePolicyID is the storage Policy Based Management (SPBM) profile ID associated with the StoragePolicyName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storagePolicyID")]
    public string? StoragePolicyId { get; init; }

    /// <summary>
    /// storagePolicyName is the storage Policy Based Management (SPBM) profile name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storagePolicyName")]
    public string? StoragePolicyName { get; init; }

    /// <summary>
    /// volumePath is the path that identifies vSphere volume vmdk
    /// </summary>
    [JsonPropertyName("volumePath")]
    public required string VolumePath { get; init; }
}
