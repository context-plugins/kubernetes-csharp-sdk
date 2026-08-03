using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CustomResourceDefinitionStatus indicates the state of the CustomResourceDefinition
/// </summary>
public record IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceDefinitionStatus
{
    /// <summary>
    /// CustomResourceDefinitionNames indicates the names to serve this CustomResourceDefinition
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceptedNames")]
    public IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceDefinitionNames? AcceptedNames { get; init; }

    /// <summary>
    /// conditions indicate state for particular aspects of a CustomResourceDefinition
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceDefinitionCondition>? Conditions { get; init; }

    /// <summary>
    /// The generation observed by the CRD controller.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("observedGeneration")]
    public long? ObservedGeneration { get; init; }

    /// <summary>
    /// storedVersions lists all versions of CustomResources that were ever persisted. Tracking these versions allows a migration path for stored versions in etcd. The field is mutable so a migration controller can finish a migration to another version (ensuring no old objects are left in storage), and then remove the rest of the versions from this list. Versions may not be removed from <c>spec.versions</c> while they exist in this list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storedVersions")]
    public IReadOnlyList<string>? StoredVersions { get; init; }
}
