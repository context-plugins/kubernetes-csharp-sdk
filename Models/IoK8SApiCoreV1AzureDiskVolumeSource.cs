using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// AzureDisk represents an Azure Data Disk mount on the host and bind mount to the pod.
/// </summary>
public record IoK8SApiCoreV1AzureDiskVolumeSource
{
    /// <summary>
    /// cachingMode is the Host Caching mode: None, Read Only, Read Write.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cachingMode")]
    public string? CachingMode { get; init; }

    /// <summary>
    /// diskName is the Name of the data disk in the blob storage
    /// </summary>
    [JsonPropertyName("diskName")]
    public required string DiskName { get; init; }

    /// <summary>
    /// diskURI is the URI of data disk in the blob storage
    /// </summary>
    [JsonPropertyName("diskURI")]
    public required string DiskUri { get; init; }

    /// <summary>
    /// fsType is Filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. "ext4", "xfs", "ntfs". Implicitly inferred to be "ext4" if unspecified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fsType")]
    public string? FsType { get; init; }

    /// <summary>
    /// kind expected values are Shared: multiple blob disks per storage account  Dedicated: single blob disk per storage account  Managed: azure managed data disk (only in managed availability set). defaults to shared
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kind")]
    public string? Kind { get; init; }

    /// <summary>
    /// readOnly Defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }
}
