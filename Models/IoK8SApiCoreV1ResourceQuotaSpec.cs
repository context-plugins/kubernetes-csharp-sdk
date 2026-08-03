using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ResourceQuotaSpec defines the desired hard limits to enforce for Quota.
/// </summary>
public record IoK8SApiCoreV1ResourceQuotaSpec
{
    /// <summary>
    /// hard is the set of desired hard limits for each named resource. More info: https://kubernetes.io/docs/concepts/policy/resource-quotas/
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hard")]
    public IReadOnlyDictionary<string, string>? Hard { get; init; }

    /// <summary>
    /// A scope selector represents the AND of the selectors represented by the scoped-resource selector requirements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopeSelector")]
    public IoK8SApiCoreV1ScopeSelector? ScopeSelector { get; init; }

    /// <summary>
    /// A collection of filters that must match each object tracked by a quota. If not specified, the quota matches all objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopes")]
    public IReadOnlyList<string>? Scopes { get; init; }
}
