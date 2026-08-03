using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CustomResourceDefinitionVersion describes a version for CRD.
/// </summary>
public record IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceDefinitionVersion
{
    /// <summary>
    /// additionalPrinterColumns specifies additional columns returned in Table output. See https://kubernetes.io/docs/reference/using-api/api-concepts/#receiving-resources-as-tables for details. If no columns are specified, a single column displaying the age of the custom resource is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalPrinterColumns")]
    public IReadOnlyList<IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceColumnDefinition>? AdditionalPrinterColumns { get; init; }

    /// <summary>
    /// deprecated indicates this version of the custom resource API is deprecated. When set to true, API requests to this version receive a warning header in the server response. Defaults to false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deprecated")]
    public bool? Deprecated { get; init; }

    /// <summary>
    /// deprecationWarning overrides the default warning returned to API clients. May only be set when <c>deprecated</c> is true. The default warning indicates this version is deprecated and recommends use of the newest served version of equal or greater stability, if one exists.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deprecationWarning")]
    public string? DeprecationWarning { get; init; }

    /// <summary>
    /// name is the version name, e.g. “v1”, “v2beta1”, etc. The custom resources are served under this version at <c>/apis/&lt;group&gt;/&lt;version&gt;/...</c> if <c>served</c> is true.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// CustomResourceValidation is a list of validation methods for CustomResources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schema")]
    public IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceValidation? Schema { get; init; }

    /// <summary>
    /// selectableFields specifies paths to fields that may be used as field selectors. A maximum of 8 selectable fields are allowed. See https://kubernetes.io/docs/concepts/overview/working-with-objects/field-selectors
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selectableFields")]
    public IReadOnlyList<IoK8SApiextensionsApiserverPkgApisApiextensionsV1SelectableField>? SelectableFields { get; init; }

    /// <summary>
    /// served is a flag enabling/disabling this version from being served via REST APIs
    /// </summary>
    [JsonPropertyName("served")]
    public required bool Served { get; init; }

    /// <summary>
    /// storage indicates this version should be used when persisting custom resources to storage. There must be exactly one version with storage=true.
    /// </summary>
    [JsonPropertyName("storage")]
    public required bool Storage { get; init; }

    /// <summary>
    /// CustomResourceSubresources defines the status and scale subresources for CustomResources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subresources")]
    public IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceSubresources? Subresources { get; init; }
}
