using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ServiceAccountSubject holds detailed information for service-account-kind subject.
/// </summary>
public record IoK8SApiFlowcontrolV1ServiceAccountSubject
{
    /// <summary>
    /// <c>name</c> is the name of matching ServiceAccount objects, or "*" to match regardless of name. Required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// <c>namespace</c> is the namespace of matching ServiceAccount objects. Required.
    /// </summary>
    [JsonPropertyName("namespace")]
    public required string Namespace { get; init; }
}
