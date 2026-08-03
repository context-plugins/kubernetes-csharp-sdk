using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Represents a volume that is populated with the contents of a git repository. Git repo volumes do not support ownership management. Git repo volumes support SELinux relabeling.
/// <para>
/// DEPRECATED: GitRepo is deprecated. To provision a container with a git repo, mount an EmptyDir into an InitContainer that clones the repo using git, then mount the EmptyDir into the Pod's container.
/// </para>
/// </summary>
public record IoK8SApiCoreV1GitRepoVolumeSource
{
    /// <summary>
    /// directory is the target directory name. Must not contain or start with '..'.  If '.' is supplied, the volume directory will be the git repository.  Otherwise, if specified, the volume will contain the git repository in the subdirectory with the given name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("directory")]
    public string? Directory { get; init; }

    /// <summary>
    /// repository is the URL
    /// </summary>
    [JsonPropertyName("repository")]
    public required string Repository { get; init; }

    /// <summary>
    /// revision is the commit hash for the specified revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    public string? Revision { get; init; }
}
