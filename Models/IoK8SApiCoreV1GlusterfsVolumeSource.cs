using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Represents a Glusterfs mount that lasts the lifetime of a pod. Glusterfs volumes do not support ownership management or SELinux relabeling.
/// </summary>
public record IoK8SApiCoreV1GlusterfsVolumeSource
{
    /// <summary>
    /// endpoints is the endpoint name that details Glusterfs topology.
    /// </summary>
    [JsonPropertyName("endpoints")]
    public required string Endpoints { get; init; }

    /// <summary>
    /// path is the Glusterfs volume path. More info: https://examples.k8s.io/volumes/glusterfs/README.md#create-a-pod
    /// </summary>
    [JsonPropertyName("path")]
    public required string Path { get; init; }

    /// <summary>
    /// readOnly here will force the Glusterfs volume to be mounted with read-only permissions. Defaults to false. More info: https://examples.k8s.io/volumes/glusterfs/README.md#create-a-pod
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }
}
