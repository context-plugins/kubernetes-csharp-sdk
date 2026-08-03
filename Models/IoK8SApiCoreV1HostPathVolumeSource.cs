using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Represents a host path mapped into a pod. Host path volumes do not support ownership management or SELinux relabeling.
/// </summary>
public record IoK8SApiCoreV1HostPathVolumeSource
{
    /// <summary>
    /// path of the directory on the host. If the path is a symlink, it will follow the link to the real path. More info: https://kubernetes.io/docs/concepts/storage/volumes#hostpath
    /// </summary>
    [JsonPropertyName("path")]
    public required string Path { get; init; }

    /// <summary>
    /// type for HostPath Volume Defaults to "" More info: https://kubernetes.io/docs/concepts/storage/volumes#hostpath
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }
}
