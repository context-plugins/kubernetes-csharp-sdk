using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CustomResourceDefinitionNames indicates the names to serve this CustomResourceDefinition
/// </summary>
public record IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceDefinitionNames
{
    /// <summary>
    /// categories is a list of grouped resources this custom resource belongs to (e.g. 'all'). This is published in API discovery documents, and used by clients to support invocations like <c>kubectl get all</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("categories")]
    public IReadOnlyList<string>? Categories { get; init; }

    /// <summary>
    /// kind is the serialized kind of the resource. It is normally CamelCase and singular. Custom resource instances will use this value as the <c>kind</c> attribute in API calls.
    /// </summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>
    /// listKind is the serialized kind of the list for this resource. Defaults to "<c>kind</c>List".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listKind")]
    public string? ListKind { get; init; }

    /// <summary>
    /// plural is the plural name of the resource to serve. The custom resources are served under <c>/apis/&lt;group&gt;/&lt;version&gt;/.../&lt;plural&gt;</c>. Must match the name of the CustomResourceDefinition (in the form <c>&lt;names.plural&gt;.&lt;group&gt;</c>). Must be all lowercase.
    /// </summary>
    [JsonPropertyName("plural")]
    public required string Plural { get; init; }

    /// <summary>
    /// shortNames are short names for the resource, exposed in API discovery documents, and used by clients to support invocations like <c>kubectl get &lt;shortname&gt;</c>. It must be all lowercase.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shortNames")]
    public IReadOnlyList<string>? ShortNames { get; init; }

    /// <summary>
    /// singular is the singular name of the resource. It must be all lowercase. Defaults to lowercased <c>kind</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("singular")]
    public string? Singular { get; init; }
}
