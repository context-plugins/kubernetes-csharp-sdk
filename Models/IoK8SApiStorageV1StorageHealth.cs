using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// StorageHealth contains storage backend health reported by a CSI driver on a node.
/// </summary>
public record IoK8SApiStorageV1StorageHealth
{
    /// <summary>
    /// healthConditions are the adverse storage backend conditions reported by the CSI driver. At most 16 conditions may be reported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthConditions")]
    public IReadOnlyList<IoK8SApiStorageV1StorageHealthCondition>? HealthConditions { get; init; }

    /// <summary>
    /// name is the CSI driver name, matching CSINodeDriver.name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
