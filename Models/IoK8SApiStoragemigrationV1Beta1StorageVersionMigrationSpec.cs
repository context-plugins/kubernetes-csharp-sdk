using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Spec of the storage version migration.
/// </summary>
public record IoK8SApiStoragemigrationV1Beta1StorageVersionMigrationSpec
{
    /// <summary>
    /// GroupResource specifies a Group and a Resource, but does not force a version.  This is useful for identifying concepts during lookup stages without having partially valid types
    /// </summary>
    [JsonPropertyName("resource")]
    public required IoK8SApimachineryPkgApisMetaV1GroupResource Resource { get; init; }
}
