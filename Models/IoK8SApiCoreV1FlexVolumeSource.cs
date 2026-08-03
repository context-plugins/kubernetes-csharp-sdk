using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// FlexVolume represents a generic volume resource that is provisioned/attached using an exec based plugin.
/// </summary>
public record IoK8SApiCoreV1FlexVolumeSource
{
    /// <summary>
    /// driver is the name of the driver to use for this volume.
    /// </summary>
    [JsonPropertyName("driver")]
    public required string Driver { get; init; }

    /// <summary>
    /// fsType is the filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. "ext4", "xfs", "ntfs". The default filesystem depends on FlexVolume script.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fsType")]
    public string? FsType { get; init; }

    /// <summary>
    /// options is Optional: this field holds extra command options if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public IReadOnlyDictionary<string, string>? Options { get; init; }

    /// <summary>
    /// readOnly is Optional: defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }

    /// <summary>
    /// LocalObjectReference contains enough information to let you locate the referenced object inside the same namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretRef")]
    public IoK8SApiCoreV1LocalObjectReference? SecretRef { get; init; }
}
