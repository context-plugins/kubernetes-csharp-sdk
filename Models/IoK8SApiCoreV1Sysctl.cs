using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Sysctl defines a kernel parameter to be set
/// </summary>
public record IoK8SApiCoreV1Sysctl
{
    /// <summary>
    /// Name of a property to set
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Value of a property to set
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value { get; init; }
}
