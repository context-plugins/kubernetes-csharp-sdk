using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// SeccompProfile defines a pod/container's seccomp profile settings. Only one profile source may be set.
/// </summary>
public record IoK8SApiCoreV1SeccompProfile
{
    /// <summary>
    /// localhostProfile indicates a profile defined in a file on the node should be used. The profile must be preconfigured on the node to work. Must be a descending path, relative to the kubelet's configured seccomp profile location. Must be set if type is "Localhost". Must NOT be set for any other type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("localhostProfile")]
    public string? LocalhostProfile { get; init; }

    /// <summary>
    /// type indicates which kind of seccomp profile will be applied. Valid options are:
    /// <para>
    /// Localhost - a profile defined in a file on the node should be used. RuntimeDefault - the container runtime default profile should be used. Unconfined - no profile should be applied.
    /// </para>
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
