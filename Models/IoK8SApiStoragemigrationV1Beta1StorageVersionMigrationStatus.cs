using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Status of the storage version migration.
/// </summary>
public record IoK8SApiStoragemigrationV1Beta1StorageVersionMigrationStatus
{
    /// <summary>
    /// The latest available observations of the migration's current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApimachineryPkgApisMetaV1Condition>? Conditions { get; init; }

    /// <summary>
    /// ResourceVersion to compare with the GC cache for performing the migration. This is the current resource version of given group, version and resource when kube-controller-manager first observes this StorageVersionMigration resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceVersion")]
    public string? ResourceVersion { get; init; }
}
