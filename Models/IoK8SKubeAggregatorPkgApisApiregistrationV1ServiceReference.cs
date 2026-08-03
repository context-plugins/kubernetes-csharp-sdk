using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ServiceReference holds a reference to Service.legacy.k8s.io
/// </summary>
public record IoK8SKubeAggregatorPkgApisApiregistrationV1ServiceReference
{
    /// <summary>
    /// Name is the name of the service
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Namespace is the namespace of the service
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// If specified, the port on the service that hosting webhook. Default to 443 for backward compatibility. <c>port</c> should be a valid port number (1-65535, inclusive).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("port")]
    public int? Port { get; init; }
}
