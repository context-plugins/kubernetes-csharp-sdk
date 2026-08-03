using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ResourceQuotaStatus defines the enforced hard limits and observed use.
/// </summary>
public record IoK8SApiCoreV1ResourceQuotaStatus
{
    /// <summary>
    /// Hard is the set of enforced hard limits for each named resource. More info: https://kubernetes.io/docs/concepts/policy/resource-quotas/
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hard")]
    public IReadOnlyDictionary<string, string>? Hard { get; init; }

    /// <summary>
    /// Used is the current observed total usage of the resource in the namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("used")]
    public IReadOnlyDictionary<string, string>? Used { get; init; }
}
