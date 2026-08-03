using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// JobTemplateSpec describes the data a Job should have when created from a template
/// </summary>
public record IoK8SApiBatchV1JobTemplateSpec
{
    /// <summary>
    /// ObjectMeta is metadata that all persisted resources must have, which includes all objects users must create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IoK8SApimachineryPkgApisMetaV1ObjectMeta? Metadata { get; init; }

    /// <summary>
    /// JobSpec describes how the job execution will look like.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spec")]
    public IoK8SApiBatchV1JobSpec? Spec { get; init; }
}
