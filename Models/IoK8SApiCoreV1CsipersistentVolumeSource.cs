using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Represents storage that is managed by an external CSI volume driver
/// </summary>
public record IoK8SApiCoreV1CsipersistentVolumeSource
{
    /// <summary>
    /// SecretReference represents a Secret Reference. It has enough information to retrieve secret in any namespace
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controllerExpandSecretRef")]
    public IoK8SApiCoreV1SecretReference? ControllerExpandSecretRef { get; init; }

    /// <summary>
    /// SecretReference represents a Secret Reference. It has enough information to retrieve secret in any namespace
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controllerPublishSecretRef")]
    public IoK8SApiCoreV1SecretReference? ControllerPublishSecretRef { get; init; }

    /// <summary>
    /// driver is the name of the driver to use for this volume. Required.
    /// </summary>
    [JsonPropertyName("driver")]
    public required string Driver { get; init; }

    /// <summary>
    /// fsType to mount. Must be a filesystem type supported by the host operating system. Ex. "ext4", "xfs", "ntfs".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fsType")]
    public string? FsType { get; init; }

    /// <summary>
    /// SecretReference represents a Secret Reference. It has enough information to retrieve secret in any namespace
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeExpandSecretRef")]
    public IoK8SApiCoreV1SecretReference? NodeExpandSecretRef { get; init; }

    /// <summary>
    /// SecretReference represents a Secret Reference. It has enough information to retrieve secret in any namespace
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodePublishSecretRef")]
    public IoK8SApiCoreV1SecretReference? NodePublishSecretRef { get; init; }

    /// <summary>
    /// SecretReference represents a Secret Reference. It has enough information to retrieve secret in any namespace
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeStageSecretRef")]
    public IoK8SApiCoreV1SecretReference? NodeStageSecretRef { get; init; }

    /// <summary>
    /// readOnly value to pass to ControllerPublishVolumeRequest. Defaults to false (read/write).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }

    /// <summary>
    /// volumeAttributes of the volume to publish.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeAttributes")]
    public IReadOnlyDictionary<string, string>? VolumeAttributes { get; init; }

    /// <summary>
    /// volumeHandle is the unique volume name returned by the CSI volume plugin’s CreateVolume to refer to the volume on all subsequent calls. Required.
    /// </summary>
    [JsonPropertyName("volumeHandle")]
    public required string VolumeHandle { get; init; }
}
