using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Represents downward API info for projecting into a projected volume. Note that this is identical to a downwardAPI volume source without the default mode.
/// </summary>
public record IoK8SApiCoreV1DownwardApiprojection
{
    /// <summary>
    /// Items is a list of DownwardAPIVolume file
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("items")]
    public IReadOnlyList<IoK8SApiCoreV1DownwardApivolumeFile>? Items { get; init; }
}
