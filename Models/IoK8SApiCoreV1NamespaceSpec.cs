using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NamespaceSpec describes the attributes on a Namespace.
/// </summary>
public record IoK8SApiCoreV1NamespaceSpec
{
    /// <summary>
    /// Finalizers is an opaque list of values that must be empty to permanently remove object from storage. More info: https://kubernetes.io/docs/tasks/administer-cluster/namespaces/
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finalizers")]
    public IReadOnlyList<string>? Finalizers { get; init; }
}
