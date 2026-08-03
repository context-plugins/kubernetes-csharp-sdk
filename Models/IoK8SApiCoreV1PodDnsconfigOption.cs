using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodDNSConfigOption defines DNS resolver options of a pod.
/// </summary>
public record IoK8SApiCoreV1PodDnsconfigOption
{
    /// <summary>
    /// Name is this DNS resolver option's name. Required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Value is this DNS resolver option's value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public string? Value { get; init; }
}
