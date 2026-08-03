using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CompositeDisruptionMode defines how individual entities within a composite pod group can be disrupted. Exactly one mode must be set.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3CompositeDisruptionMode
{
    /// <summary>
    /// AllCompositeDisruptionMode means that children of a CompositePodGroup can only be disrupted or preempted together.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("all")]
    public object? All { get; init; }

    /// <summary>
    /// SingleCompositeDisruptionMode means that individual children of a CompositePodGroup can be disrupted or preempted independently.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("single")]
    public object? Single { get; init; }
}
