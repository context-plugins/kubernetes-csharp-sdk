using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ResourcePolicyRule is a predicate that matches some resource requests, testing the request's verb and the target resource. A ResourcePolicyRule matches a resource request if and only if: (a) at least one member of verbs matches the request, (b) at least one member of apiGroups matches the request, (c) at least one member of resources matches the request, and (d) either (d1) the request does not specify a namespace (i.e., <c>Namespace==""</c>) and clusterScope is true or (d2) the request specifies a namespace and least one member of namespaces matches the request's namespace.
/// </summary>
public record IoK8SApiFlowcontrolV1ResourcePolicyRule
{
    /// <summary>
    /// <c>apiGroups</c> is a list of matching API groups and may not be empty. "*" matches all API groups and, if present, must be the only entry. Required.
    /// </summary>
    [JsonPropertyName("apiGroups")]
    public required IReadOnlyList<string> ApiGroups { get; init; }

    /// <summary>
    /// <c>clusterScope</c> indicates whether to match requests that do not specify a namespace (which happens either because the resource is not namespaced or the request targets all namespaces). If this field is omitted or false then the <c>namespaces</c> field must contain a non-empty list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterScope")]
    public bool? ClusterScope { get; init; }

    /// <summary>
    /// <c>namespaces</c> is a list of target namespaces that restricts matches.  A request that specifies a target namespace matches only if either (a) this list contains that target namespace or (b) this list contains "*".  Note that "*" matches any specified namespace but does not match a request that _does not specify_ a namespace (see the <c>clusterScope</c> field for that). This list may be empty, but only if <c>clusterScope</c> is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaces")]
    public IReadOnlyList<string>? Namespaces { get; init; }

    /// <summary>
    /// <c>resources</c> is a list of matching resources (i.e., lowercase and plural) with, if desired, subresource.  For example, [ "services", "nodes/status" ].  This list may not be empty. "*" matches all resources and, if present, must be the only entry. Required.
    /// </summary>
    [JsonPropertyName("resources")]
    public required IReadOnlyList<string> Resources { get; init; }

    /// <summary>
    /// <c>verbs</c> is a list of matching verbs and may not be empty. "*" matches all verbs and, if present, must be the only entry. Required.
    /// </summary>
    [JsonPropertyName("verbs")]
    public required IReadOnlyList<string> Verbs { get; init; }
}
