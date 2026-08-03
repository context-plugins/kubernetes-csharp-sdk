using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeploymentSpec is the specification of the desired behavior of the Deployment.
/// </summary>
public record IoK8SApiAppsV1DeploymentSpec
{
    /// <summary>
    /// Minimum number of seconds for which a newly created pod should be ready without any of its container crashing, for it to be considered available. Defaults to 0 (pod will be considered available as soon as it is ready)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minReadySeconds")]
    public int? MinReadySeconds { get; init; }

    /// <summary>
    /// Indicates that the deployment is paused.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paused")]
    public bool? Paused { get; init; }

    /// <summary>
    /// The maximum time in seconds for a deployment to make progress before it is considered to be failed. The deployment controller will continue to process failed deployments and a condition with a ProgressDeadlineExceeded reason will be surfaced in the deployment status. Note that progress will not be estimated during the time a deployment is paused. Defaults to 600s.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("progressDeadlineSeconds")]
    public int? ProgressDeadlineSeconds { get; init; }

    /// <summary>
    /// Number of desired pods. This is a pointer to distinguish between explicit zero and not specified. Defaults to 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicas")]
    public int? Replicas { get; init; }

    /// <summary>
    /// The number of old ReplicaSets to retain to allow rollback. This is a pointer to distinguish between explicit zero and not specified. Defaults to 10.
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
    /// DeploymentStrategy describes how to replace existing pods with new ones.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strategy")]
    public IoK8SApiAppsV1DeploymentStrategy? Strategy { get; init; }

    /// <summary>
    /// PodTemplateSpec describes the data a pod should have when created from a template
    /// </summary>
    [JsonPropertyName("template")]
    public required IoK8SApiCoreV1PodTemplateSpec Template { get; init; }
}
