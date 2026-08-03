using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// APIResource specifies the name of a resource and whether it is namespaced.
/// </summary>
public record IoK8SApimachineryPkgApisMetaV1Apiresource
{
    /// <summary>
    /// categories is a list of the grouped resources this resource belongs to (e.g. 'all')
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("categories")]
    public IReadOnlyList<string>? Categories { get; init; }

    /// <summary>
    /// group is the preferred group of the resource.  Empty implies the group of the containing resource list. For subresources, this may have a different value, for example: Scale".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public string? Group { get; init; }

    /// <summary>
    /// kind is the kind for the resource (e.g. 'Foo' is the kind for a resource 'foo')
    /// </summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>
    /// name is the plural name of the resource.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// namespaced indicates if a resource is namespaced or not.
    /// </summary>
    [JsonPropertyName("namespaced")]
    public required bool Namespaced { get; init; }

    /// <summary>
    /// shortNames is a list of suggested short names of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shortNames")]
    public IReadOnlyList<string>? ShortNames { get; init; }

    /// <summary>
    /// singularName is the singular name of the resource.  This allows clients to handle plural and singular opaquely. The singularName is more correct for reporting status on a single item and both singular and plural are allowed from the kubectl CLI interface.
    /// </summary>
    [JsonPropertyName("singularName")]
    public required string SingularName { get; init; }

    /// <summary>
    /// The hash value of the storage version, the version this resource is converted to when written to the data store. Value must be treated as opaque by clients. Only equality comparison on the value is valid. This is an alpha feature and may change or be removed in the future. The field is populated by the apiserver only if the StorageVersionHash feature gate is enabled. This field will remain optional even if it graduates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageVersionHash")]
    public string? StorageVersionHash { get; init; }

    /// <summary>
    /// verbs is a list of supported kube verbs (this includes get, list, watch, create, update, patch, delete, deletecollection, and proxy)
    /// </summary>
    [JsonPropertyName("verbs")]
    public required IReadOnlyList<string> Verbs { get; init; }

    /// <summary>
    /// version is the preferred version of the resource.  Empty implies the version of the containing resource list For subresources, this may have a different value, for example: v1 (while inside a v1beta1 version of the core resource's group)".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }
}
