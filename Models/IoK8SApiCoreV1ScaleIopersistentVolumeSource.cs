using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ScaleIOPersistentVolumeSource represents a persistent ScaleIO volume
/// </summary>
public record IoK8SApiCoreV1ScaleIopersistentVolumeSource
{
    /// <summary>
    /// fsType is the filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. "ext4", "xfs", "ntfs". Default is "xfs"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fsType")]
    public string? FsType { get; init; }

    /// <summary>
    /// gateway is the host address of the ScaleIO API Gateway.
    /// </summary>
    [JsonPropertyName("gateway")]
    public required string Gateway { get; init; }

    /// <summary>
    /// protectionDomain is the name of the ScaleIO Protection Domain for the configured storage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protectionDomain")]
    public string? ProtectionDomain { get; init; }

    /// <summary>
    /// readOnly defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }

    /// <summary>
    /// SecretReference represents a Secret Reference. It has enough information to retrieve secret in any namespace
    /// </summary>
    [JsonPropertyName("secretRef")]
    public required IoK8SApiCoreV1SecretReference SecretRef { get; init; }

    /// <summary>
    /// sslEnabled is the flag to enable/disable SSL communication with Gateway, default false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sslEnabled")]
    public bool? SslEnabled { get; init; }

    /// <summary>
    /// storageMode indicates whether the storage for a volume should be ThickProvisioned or ThinProvisioned. Default is ThinProvisioned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageMode")]
    public string? StorageMode { get; init; }

    /// <summary>
    /// storagePool is the ScaleIO Storage Pool associated with the protection domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storagePool")]
    public string? StoragePool { get; init; }

    /// <summary>
    /// system is the name of the storage system as configured in ScaleIO.
    /// </summary>
    [JsonPropertyName("system")]
    public required string System { get; init; }

    /// <summary>
    /// volumeName is the name of a volume already created in the ScaleIO system that is associated with this volume source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeName")]
    public string? VolumeName { get; init; }
}
