using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ReplicaSetSpec is the specification of a ReplicaSet.
/// </summary>
public record IoK8SApiAppsV1ReplicaSetSpec
{
    /// <summary>
    /// Minimum number of seconds for which a newly created pod should be ready without any of its container crashing, for it to be considered available. Defaults to 0 (pod will be considered available as soon as it is ready)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minReadySeconds")]
    public int? MinReadySeconds { get; init; }

    /// <summary>
    /// Replicas is the number of desired pods. This is a pointer to distinguish between explicit zero and unspecified. Defaults to 1. More info: https://kubernetes.io/docs/concepts/workloads/controllers/replicaset
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicas")]
    public int? Replicas { get; init; }

    /// <summary>
    /// A label selector is a label query over a set of resources. The result of matchLabels and matchExpressions are ANDed. An empty label selector matches all objects. A null label selector matches no objects.
    /// </summary>
    [JsonPropertyName("selector")]
    public required IoK8SApimachineryPkgApisMetaV1LabelSelector Selector { get; init; }

    /// <summary>
    /// PodTemplateSpec describes the data a pod should have when created from a template
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("template")]
    public IoK8SApiCoreV1PodTemplateSpec? Template { get; init; }
}
