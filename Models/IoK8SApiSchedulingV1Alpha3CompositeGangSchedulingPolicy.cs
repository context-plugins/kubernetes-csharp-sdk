using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CompositeGangSchedulingPolicy indicates that the groups belonging to the composite group should be scheduled using all-or-nothing semantics.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3CompositeGangSchedulingPolicy
{
    /// <summary>
    /// minGroupCount is the minimum number of child groups that must be schedulable or scheduled at the same time for the scheduler to admit the entire group. It must be a positive integer.
    /// </summary>
    [JsonPropertyName("minGroupCount")]
    public required int MinGroupCount { get; init; }
}
