using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodExtendedResourceClaimStatus is stored in the PodStatus for the extended resource requests backed by DRA. It stores the generated name for the corresponding special ResourceClaim created by the scheduler.
/// </summary>
public record IoK8SApiCoreV1PodExtendedResourceClaimStatus
{
    /// <summary>
    /// RequestMappings identifies the mapping of &lt;container, extended resource backed by DRA&gt; to  device request in the generated ResourceClaim.
    /// </summary>
    [JsonPropertyName("requestMappings")]
    public required IReadOnlyList<IoK8SApiCoreV1ContainerExtendedResourceRequest> RequestMappings { get; init; }

    /// <summary>
    /// ResourceClaimName is the name of the ResourceClaim that was generated for the Pod in the namespace of the Pod.
    /// </summary>
    [JsonPropertyName("resourceClaimName")]
    public required string ResourceClaimName { get; init; }
}
