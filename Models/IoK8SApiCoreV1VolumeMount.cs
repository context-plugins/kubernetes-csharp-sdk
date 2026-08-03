using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// VolumeMount describes a mounting of a Volume within a container.
/// </summary>
public record IoK8SApiCoreV1VolumeMount
{
    /// <summary>
    /// bindMountOptions is the list of additional bind mount options to apply when mounting this volume into the container. Allowed values are noexec, nodev, and nosuid. These are Linux mount options and have no effect on Windows nodes. This field is not supported with image volumes. This is an alpha field and requires enabling the VolumeBindMountOptions feature gate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bindMountOptions")]
    public IReadOnlyList<string>? BindMountOptions { get; init; }

    /// <summary>
    /// Path within the container at which the volume should be mounted.
    /// </summary>
    [JsonPropertyName("mountPath")]
    public required string MountPath { get; init; }

    /// <summary>
    /// mountPropagation determines how mounts are propagated from the host to container and the other way around. When not set, MountPropagationNone is used. This field is beta in 1.10. When RecursiveReadOnly is set to IfPossible or to Enabled, MountPropagation must be None or unspecified (which defaults to None).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mountPropagation")]
    public string? MountPropagation { get; init; }

    /// <summary>
    /// This must match the Name of a Volume.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Mounted read-only if true, read-write otherwise (false or unspecified). Defaults to false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }

    /// <summary>
    /// RecursiveReadOnly specifies whether read-only mounts should be handled recursively.
    /// <para>
    /// If ReadOnly is false, this field has no meaning and must be unspecified.
    /// </para>
    /// <para>
    /// If ReadOnly is true, and this field is set to Disabled, the mount is not made recursively read-only.  If this field is set to IfPossible, the mount is made recursively read-only, if it is supported by the container runtime.  If this field is set to Enabled, the mount is made recursively read-only if it is supported by the container runtime, otherwise the pod will not be started and an error will be generated to indicate the reason.
    /// </para>
    /// <para>
    /// If this field is set to IfPossible or Enabled, MountPropagation must be set to None (or be unspecified, which defaults to None).
    /// </para>
    /// <para>
    /// If this field is not specified, it is treated as an equivalent of Disabled.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recursiveReadOnly")]
    public string? RecursiveReadOnly { get; init; }

    /// <summary>
    /// Path within the volume from which the container's volume should be mounted. Defaults to "" (volume's root).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subPath")]
    public string? SubPath { get; init; }

    /// <summary>
    /// Expanded path within the volume from which the container's volume should be mounted. Behaves similarly to SubPath but environment variable references $(VAR_NAME) are expanded using the container's environment. Defaults to "" (volume's root). SubPathExpr and SubPath are mutually exclusive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subPathExpr")]
    public string? SubPathExpr { get; init; }
}
