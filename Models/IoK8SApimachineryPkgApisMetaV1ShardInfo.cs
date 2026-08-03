using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ShardInfo describes the shard selector that was applied to produce a list response. Its presence on a list response indicates the list is a filtered subset.
/// </summary>
public record IoK8SApimachineryPkgApisMetaV1ShardInfo
{
    /// <summary>
    /// selector is the shard selector string from the request, echoed back so clients can verify which shard they received and merge responses from multiple shards.
    /// </summary>
    [JsonPropertyName("selector")]
    public required string Selector { get; init; }
}
