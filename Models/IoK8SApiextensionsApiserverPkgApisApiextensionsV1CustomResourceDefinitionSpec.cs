using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CustomResourceDefinitionSpec describes how a user wants their resource to appear
/// </summary>
public record IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceDefinitionSpec
{
    /// <summary>
    /// CustomResourceConversion describes how to convert different versions of a CR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conversion")]
    public IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceConversion? Conversion { get; init; }

    /// <summary>
    /// group is the API group of the defined custom resource. The custom resources are served under <c>/apis/&lt;group&gt;/...</c>. Must match the name of the CustomResourceDefinition (in the form <c>&lt;names.plural&gt;.&lt;group&gt;</c>).
    /// </summary>
    [JsonPropertyName("group")]
    public required string Group { get; init; }

    /// <summary>
    /// CustomResourceDefinitionNames indicates the names to serve this CustomResourceDefinition
    /// </summary>
    [JsonPropertyName("names")]
    public required IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceDefinitionNames Names { get; init; }

    /// <summary>
    /// preserveUnknownFields indicates that object fields which are not specified in the OpenAPI schema should be preserved when persisting to storage. apiVersion, kind, metadata and known fields inside metadata are always preserved. This field is deprecated in favor of setting <c>x-preserve-unknown-fields</c> to true in <c>spec.versions[*].schema.openAPIV3Schema</c>. See https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definitions/#field-pruning for details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preserveUnknownFields")]
    public bool? PreserveUnknownFields { get; init; }

    /// <summary>
    /// scope indicates whether the defined custom resource is cluster- or namespace-scoped. Allowed values are <c>Cluster</c> and <c>Namespaced</c>.
    /// </summary>
    [JsonPropertyName("scope")]
    public required string Scope { get; init; }

    /// <summary>
    /// versions is the list of all API versions of the defined custom resource. Version names are used to compute the order in which served versions are listed in API discovery. If the version string is "kube-like", it will sort above non "kube-like" version strings, which are ordered lexicographically. "Kube-like" versions start with a "v", then are followed by a number (the major version), then optionally the string "alpha" or "beta" and another number (the minor version). These are sorted first by GA &gt; beta &gt; alpha (where GA is a version with no suffix such as beta or alpha), and then by comparing major version, then minor version. An example sorted list of versions: v10, v2, v1, v11beta2, v10beta3, v3beta1, v12alpha1, v11alpha2, foo1, foo10.
    /// </summary>
    [JsonPropertyName("versions")]
    public required IReadOnlyList<IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceDefinitionVersion> Versions { get; init; }
}
