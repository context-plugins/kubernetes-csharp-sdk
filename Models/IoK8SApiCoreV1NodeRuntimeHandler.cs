using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NodeRuntimeHandler is a set of runtime handler information.
/// </summary>
public record IoK8SApiCoreV1NodeRuntimeHandler
{
    /// <summary>
    /// NodeRuntimeHandlerFeatures is a set of features implemented by the runtime handler.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("features")]
    public IoK8SApiCoreV1NodeRuntimeHandlerFeatures? Features { get; init; }

    /// <summary>
    /// Runtime handler name. Empty for the default runtime handler.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
