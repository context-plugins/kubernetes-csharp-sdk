using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CSINodeSpec holds information about the specification of all CSI drivers installed on a node
/// </summary>
public record IoK8SApiStorageV1CsinodeSpec
{
    /// <summary>
    /// drivers is a list of information of all CSI Drivers existing on a node. If all drivers in the list are uninstalled, this can become empty.
    /// </summary>
    [JsonPropertyName("drivers")]
    public required IReadOnlyList<IoK8SApiStorageV1CsinodeDriver> Drivers { get; init; }
}
