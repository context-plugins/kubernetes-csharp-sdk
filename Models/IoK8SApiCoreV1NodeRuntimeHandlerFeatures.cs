using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NodeRuntimeHandlerFeatures is a set of features implemented by the runtime handler.
/// </summary>
public record IoK8SApiCoreV1NodeRuntimeHandlerFeatures
{
    /// <summary>
    /// RecursiveReadOnlyMounts is set to true if the runtime handler supports RecursiveReadOnlyMounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recursiveReadOnlyMounts")]
    public bool? RecursiveReadOnlyMounts { get; init; }

    /// <summary>
    /// UserNamespaces is set to true if the runtime handler supports UserNamespaces, including for volumes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userNamespaces")]
    public bool? UserNamespaces { get; init; }
}
