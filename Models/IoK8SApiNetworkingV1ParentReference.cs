using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ParentReference describes a reference to a parent object.
/// </summary>
public record IoK8SApiNetworkingV1ParentReference
{
    /// <summary>
    /// group is the group of the object being referenced.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public string? Group { get; init; }

    /// <summary>
    /// name is the name of the object being referenced.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// namespace is the namespace of the object being referenced.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// resource is the resource of the object being referenced.
    /// </summary>
    [JsonPropertyName("resource")]
    public required string Resource { get; init; }
}
