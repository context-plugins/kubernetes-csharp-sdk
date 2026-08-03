using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// API server instances report the versions they can decode and the version they encode objects to when persisting objects in the backend.
/// </summary>
public record IoK8SApiApiserverinternalV1Alpha1StorageVersionStatus
{
    /// <summary>
    /// commonEncodingVersion is set to an encoding storage version if all API server instances share that same version. If they don't share one storage version, this field is left empty. API servers should finish updating its storageVersionStatus entry before serving write operations, so that this field will be in sync with the reality.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commonEncodingVersion")]
    public string? CommonEncodingVersion { get; init; }

    /// <summary>
    /// conditions lists the latest available observations of the storageVersion's state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApiApiserverinternalV1Alpha1StorageVersionCondition>? Conditions { get; init; }

    /// <summary>
    /// storageVersions lists the reported versions per API server instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageVersions")]
    public IReadOnlyList<IoK8SApiApiserverinternalV1Alpha1ServerStorageVersion>? StorageVersions { get; init; }
}
