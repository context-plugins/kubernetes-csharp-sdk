using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CompositePodGroupSchedulingPolicy defines the scheduling configuration for a CompositePodGroup. Exactly one policy must be set.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3CompositePodGroupSchedulingPolicy
{
    /// <summary>
    /// CompositeBasicSchedulingPolicy indicates that the groups belonging to the composite group should be scheduled independently.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basic")]
    public object? Basic { get; init; }

    /// <summary>
    /// CompositeGangSchedulingPolicy indicates that the groups belonging to the composite group should be scheduled using all-or-nothing semantics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gang")]
    public IoK8SApiSchedulingV1Alpha3CompositeGangSchedulingPolicy? Gang { get; init; }
}
