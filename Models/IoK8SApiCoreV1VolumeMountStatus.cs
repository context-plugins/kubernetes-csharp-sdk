using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// VolumeMountStatus shows status of volume mounts.
/// </summary>
public record IoK8SApiCoreV1VolumeMountStatus
{
    /// <summary>
    /// MountPath corresponds to the original VolumeMount.
    /// </summary>
    [JsonPropertyName("mountPath")]
    public required string MountPath { get; init; }

    /// <summary>
    /// Name corresponds to the name of the original VolumeMount.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// ReadOnly corresponds to the original VolumeMount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }

    /// <summary>
    /// RecursiveReadOnly must be set to Disabled, Enabled, or unspecified (for non-readonly mounts). An IfPossible value in the original VolumeMount must be translated to Disabled or Enabled, depending on the mount result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recursiveReadOnly")]
    public string? RecursiveReadOnly { get; init; }

    /// <summary>
    /// VolumeStatus represents the status of a mounted volume. At most one of its members must be specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeStatus")]
    public IoK8SApiCoreV1VolumeStatus? VolumeStatus { get; init; }
}
