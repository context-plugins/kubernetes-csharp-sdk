using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ServiceReference holds a reference to Service.legacy.k8s.io
/// </summary>
public record IoK8SApiAdmissionregistrationV1ServiceReference
{
    /// <summary>
    /// name is the name of the service. Required
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// namespace is the namespace of the service. Required
    /// </summary>
    [JsonPropertyName("namespace")]
    public required string Namespace { get; init; }

    /// <summary>
    /// path is an optional URL path which will be sent in any request to this service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("path")]
    public string? Path { get; init; }

    /// <summary>
    /// port is the port on the service that hosts the webhook. Default to 443 for backward compatibility. <c>port</c> should be a valid port number (1-65535, inclusive).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("port")]
    public int? Port { get; init; }
}
