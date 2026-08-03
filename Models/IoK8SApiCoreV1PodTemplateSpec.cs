using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodTemplateSpec describes the data a pod should have when created from a template
/// </summary>
public record IoK8SApiCoreV1PodTemplateSpec
{
    /// <summary>
    /// ObjectMeta is metadata that all persisted resources must have, which includes all objects users must create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IoK8SApimachineryPkgApisMetaV1ObjectMeta? Metadata { get; init; }

    /// <summary>
    /// PodSpec is a description of a pod.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spec")]
    public IoK8SApiCoreV1PodSpec? Spec { get; init; }
}
