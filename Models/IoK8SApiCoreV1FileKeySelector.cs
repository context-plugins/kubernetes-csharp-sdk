using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// FileKeySelector selects a key of the env file.
/// </summary>
public record IoK8SApiCoreV1FileKeySelector
{
    /// <summary>
    /// The key within the env file. An invalid key will prevent the pod from starting. The keys defined within a source may consist of any printable ASCII characters except '='. During Alpha stage of the EnvFiles feature gate, the key size is limited to 128 characters.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key { get; init; }

    /// <summary>
    /// Specify whether the file or its key must be defined. If the file or key does not exist, then the env var is not published. If optional is set to true and the specified key does not exist, the environment variable will not be set in the Pod's containers.
    /// <para>
    /// If optional is set to false and the specified key does not exist, an error will be returned during Pod creation.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optional")]
    public bool? Optional { get; init; }

    /// <summary>
    /// The path within the volume from which to select the file. Must be relative and may not contain the '..' path or start with '..'.
    /// </summary>
    [JsonPropertyName("path")]
    public required string Path { get; init; }

    /// <summary>
    /// The name of the volume mount containing the env file.
    /// </summary>
    [JsonPropertyName("volumeName")]
    public required string VolumeName { get; init; }
}
