using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NodeAllocatableResourceClaimStatus describes the status of node allocatable resources allocated via DRA.
/// </summary>
public record IoK8SApiCoreV1NodeAllocatableResourceClaimStatus
{
    /// <summary>
    /// Containers lists the names of all containers in this pod that reference the claim.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containers")]
    public IReadOnlyList<string>? Containers { get; init; }

    /// <summary>
    /// Mapping contains allocations through devices mapped in the device spec's <c>nodeAllocatableResources[...].mapping</c> field. This is used by kubelet for pod level and container-level cgroup enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mapping")]
    public IReadOnlyList<IoK8SApiCoreV1NodeAllocatableMappedResources>? Mapping { get; init; }

    /// <summary>
    /// Overhead contains allocations through devices mapped in the device spec's <c>nodeAllocatableResources[...].overhead</c> field. This is used by kubelet for pod level and container-level cgroup enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overhead")]
    public IReadOnlyList<IoK8SApiCoreV1NodeAllocatableOverheadResources>? Overhead { get; init; }

    /// <summary>
    /// ResourceClaimName is the resource claim referenced by the pod that resulted in this node allocatable resource allocation.
    /// </summary>
    [JsonPropertyName("resourceClaimName")]
    public required string ResourceClaimName { get; init; }
}
