using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodSchedulingGroup identifies the runtime scheduling group instance that a Pod belongs to. The scheduler uses this information to apply workload-aware scheduling semantics. Exactly one field must be specified.
/// </summary>
public record IoK8SApiCoreV1PodSchedulingGroup
{
    /// <summary>
    /// PodGroupName specifies the name of the standalone PodGroup object that represents the runtime instance of this group. Must be a DNS subdomain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podGroupName")]
    public string? PodGroupName { get; init; }
}
