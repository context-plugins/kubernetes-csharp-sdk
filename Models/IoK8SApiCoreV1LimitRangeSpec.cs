using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// LimitRangeSpec defines a min/max usage limit for resources that match on kind.
/// </summary>
public record IoK8SApiCoreV1LimitRangeSpec
{
    /// <summary>
    /// Limits is the list of LimitRangeItem objects that are enforced.
    /// </summary>
    [JsonPropertyName("limits")]
    public required IReadOnlyList<IoK8SApiCoreV1LimitRangeItem> Limits { get; init; }
}
