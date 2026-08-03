using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CustomResourceValidation is a list of validation methods for CustomResources.
/// </summary>
public record IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceValidation
{
    /// <summary>
    /// JSONSchemaProps is a JSON-Schema following Specification Draft 4 (http://json-schema.org/).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("openAPIV3Schema")]
    public IoK8SApiextensionsApiserverPkgApisApiextensionsV1JsonschemaProps? OpenApiv3Schema { get; init; }
}
