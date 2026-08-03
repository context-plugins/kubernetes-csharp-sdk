using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// LinuxContainerUser represents user identity information in Linux containers
/// </summary>
public record IoK8SApiCoreV1LinuxContainerUser
{
    /// <summary>
    /// GID is the primary gid initially attached to the first process in the container
    /// </summary>
    [JsonPropertyName("gid")]
    public required long Gid { get; init; }

    /// <summary>
    /// SupplementalGroups are the supplemental groups initially attached to the first process in the container
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supplementalGroups")]
    public IReadOnlyList<long>? SupplementalGroups { get; init; }

    /// <summary>
    /// UID is the primary uid initially attached to the first process in the container
    /// </summary>
    [JsonPropertyName("uid")]
    public required long Uid { get; init; }
}
