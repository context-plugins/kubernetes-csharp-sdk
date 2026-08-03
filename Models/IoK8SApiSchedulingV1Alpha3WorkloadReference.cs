using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// WorkloadReference references the Workload object together with the template that was used to create a particular PodGroup.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3WorkloadReference
{
    /// <summary>
    /// templateName is the name of a template within the Workload object that was used to create a pod group. It must be a DNS label. This field is required.
    /// </summary>
    [JsonPropertyName("templateName")]
    public required string TemplateName { get; init; }

    /// <summary>
    /// workloadName is the name of the Workload object that contains a template that was used when creating a pod group. It must be a DNS name. This field is required.
    /// </summary>
    [JsonPropertyName("workloadName")]
    public required string WorkloadName { get; init; }
}
