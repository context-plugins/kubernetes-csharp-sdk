using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DaemonSetSpec is the specification of a daemon set.
/// </summary>
public record IoK8SApiAppsV1DaemonSetSpec
{
    /// <summary>
    /// The minimum number of seconds for which a newly created DaemonSet pod should be ready without any of its container crashing, for it to be considered available. Defaults to 0 (pod will be considered available as soon as it is ready).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minReadySeconds")]
    public int? MinReadySeconds { get; init; }

    /// <summary>
    /// The number of old history to retain to allow rollback. This is a pointer to distinguish between explicit zero and not specified. Defaults to 10.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revisionHistoryLimit")]
    public int? RevisionHistoryLimit { get; init; }

    /// <summary>
    /// A label selector is a label query over a set of resources. The result of matchLabels and matchExpressions are ANDed. An empty label selector matches all objects. A null label selector matches no objects.
    /// </summary>
    [JsonPropertyName("selector")]
    public required IoK8SApimachineryPkgApisMetaV1LabelSelector Selector { get; init; }

    /// <summary>
    /// PodTemplateSpec describes the data a pod should have when created from a template
    /// </summary>
    [JsonPropertyName("template")]
    public required IoK8SApiCoreV1PodTemplateSpec Template { get; init; }

    /// <summary>
    /// DaemonSetUpdateStrategy is a struct used to control the update strategy for a DaemonSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateStrategy")]
    public IoK8SApiAppsV1DaemonSetUpdateStrategy? UpdateStrategy { get; init; }
}
