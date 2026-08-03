using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CSINodeStatus contains health and status information for storage on a node.
/// </summary>
public record IoK8SApiStorageV1CsinodeStatus
{
    /// <summary>
    /// storageHealth contains backend health reports for CSI drivers registered on the node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageHealth")]
    public IReadOnlyList<IoK8SApiStorageV1StorageHealth>? StorageHealth { get; init; }
}
