using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Affinity is a group of affinity scheduling rules.
/// </summary>
public record IoK8SApiCoreV1Affinity
{
    /// <summary>
    /// Node affinity is a group of node affinity scheduling rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeAffinity")]
    public IoK8SApiCoreV1NodeAffinity? NodeAffinity { get; init; }

    /// <summary>
    /// Pod affinity is a group of inter pod affinity scheduling rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podAffinity")]
    public IoK8SApiCoreV1PodAffinity? PodAffinity { get; init; }

    /// <summary>
    /// Pod anti affinity is a group of inter pod anti affinity scheduling rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podAntiAffinity")]
    public IoK8SApiCoreV1PodAntiAffinity? PodAntiAffinity { get; init; }
}
