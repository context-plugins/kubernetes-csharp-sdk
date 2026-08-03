using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// TypedLocalObjectReference allows to reference typed object inside the same namespace.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3TypedLocalObjectReference
{
    /// <summary>
    /// apiGroup is the group for the resource being referenced. If APIGroup is empty, the specified Kind must be in the core API group. For any other third-party types, setting APIGroup is required. It must be a DNS subdomain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiGroup")]
    public string? ApiGroup { get; init; }

    /// <summary>
    /// kind is the type of resource being referenced. It must be a path segment name.
    /// </summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>
    /// name is the name of resource being referenced. It must be a path segment name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
