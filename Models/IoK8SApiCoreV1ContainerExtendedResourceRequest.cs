using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ContainerExtendedResourceRequest has the mapping of container name, extended resource name to the device request name.
/// </summary>
public record IoK8SApiCoreV1ContainerExtendedResourceRequest
{
    /// <summary>
    /// The name of the container requesting resources.
    /// </summary>
    [JsonPropertyName("containerName")]
    public required string ContainerName { get; init; }

    /// <summary>
    /// The name of the request in the special ResourceClaim which corresponds to the extended resource.
    /// </summary>
    [JsonPropertyName("requestName")]
    public required string RequestName { get; init; }

    /// <summary>
    /// The name of the extended resource in that container which gets backed by DRA.
    /// </summary>
    [JsonPropertyName("resourceName")]
    public required string ResourceName { get; init; }
}
