using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ResourcePoolStatusRequestStatus contains the calculated pool status information.
/// </summary>
public record IoK8SApiResourceV1Alpha3ResourcePoolStatusRequestStatus
{
    /// <summary>
    /// Conditions provide information about the state of the request. A condition with type=Complete or type=Failed will always be set when the status is populated.
    /// <para>
    /// Known condition types: - "Complete": True when the request has been processed successfully - "Failed": True when the request could not be processed
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApimachineryPkgApisMetaV1Condition>? Conditions { get; init; }

    /// <summary>
    /// PoolCount is the total number of pools that matched the filter criteria, regardless of truncation. This helps users understand how many pools exist even when the response is truncated. A value of 0 means no pools matched the filter criteria.
    /// </summary>
    [JsonPropertyName("poolCount")]
    public required int PoolCount { get; init; }

    /// <summary>
    /// Pools contains the first <c>spec.limit</c> matching pools, sorted by driver then pool name. If <c>len(pools) &lt; poolCount</c>, the list was truncated. When omitted, no pools matched the request filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pools")]
    public IReadOnlyList<IoK8SApiResourceV1Alpha3PoolStatus>? Pools { get; init; }
}
