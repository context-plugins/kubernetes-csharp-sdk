using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CrossVersionObjectReference contains enough information to let you identify the referred resource.
/// </summary>
public record IoK8SApiAutoscalingV2CrossVersionObjectReference
{
    /// <summary>
    /// apiVersion is the API version of the referent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiVersion")]
    public string? ApiVersion { get; init; }

    /// <summary>
    /// kind is the kind of the referent; More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds
    /// </summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>
    /// name is the name of the referent; More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/names/#names
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
