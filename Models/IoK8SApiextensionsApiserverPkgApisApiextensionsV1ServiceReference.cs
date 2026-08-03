using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ServiceReference holds a reference to Service.legacy.k8s.io
/// </summary>
public record IoK8SApiextensionsApiserverPkgApisApiextensionsV1ServiceReference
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
    /// path is an optional URL path at which the webhook will be contacted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("path")]
    public string? Path { get; init; }

    /// <summary>
    /// port is an optional service port at which the webhook will be contacted. <c>port</c> should be a valid port number (1-65535, inclusive). Defaults to 443 for backward compatibility.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("port")]
    public int? Port { get; init; }
}
