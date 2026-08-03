using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// TypedLocalObjectReference contains enough information to let you locate the typed referenced object inside the same namespace.
/// </summary>
public record IoK8SApiCoreV1TypedLocalObjectReference
{
    /// <summary>
    /// APIGroup is the group for the resource being referenced. If APIGroup is not specified, the specified Kind must be in the core API group. For any other third-party types, APIGroup is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiGroup")]
    public string? ApiGroup { get; init; }

    /// <summary>
    /// Kind is the type of resource being referenced
    /// </summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>
    /// Name is the name of resource being referenced
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
