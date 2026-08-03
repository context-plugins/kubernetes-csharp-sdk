using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// WorkloadSpec defines the desired state of a Workload.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3WorkloadSpec
{
    /// <summary>
    /// compositePodGroupTemplates is the list of CompositePodGroup templates that make up the Workload. The maximum number of templates is 8. This field is immutable. Exactly one of CompositePodGroupTemplates and PodGroupTemplates must be set.
    /// <para>
    /// This field is used only when the CompositePodGroup feature gate is enabled.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compositePodGroupTemplates")]
    public IReadOnlyList<IoK8SApiSchedulingV1Alpha3CompositePodGroupTemplate>? CompositePodGroupTemplates { get; init; }

    /// <summary>
    /// TypedLocalObjectReference allows to reference typed object inside the same namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controllerRef")]
    public IoK8SApiSchedulingV1Alpha3TypedLocalObjectReference? ControllerRef { get; init; }

    /// <summary>
    /// podGroupTemplates is the list of templates that make up the Workload. The maximum number of templates is 8. Templates cannot be added or removed after the workload is created. Existing templates may still be updated where their individual fields allow it. Exactly one of CompositePodGroupTemplates and PodGroupTemplates must be set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podGroupTemplates")]
    public IReadOnlyList<IoK8SApiSchedulingV1Alpha3PodGroupTemplate>? PodGroupTemplates { get; init; }
}
