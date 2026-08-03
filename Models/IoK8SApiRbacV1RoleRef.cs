using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// RoleRef contains information that points to the role being used
/// </summary>
public record IoK8SApiRbacV1RoleRef
{
    /// <summary>
    /// apiGroup is the group for the resource being referenced
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiGroup")]
    public string? ApiGroup { get; init; }

    /// <summary>
    /// kind is the type of resource being referenced
    /// </summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>
    /// name is the name of resource being referenced
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
