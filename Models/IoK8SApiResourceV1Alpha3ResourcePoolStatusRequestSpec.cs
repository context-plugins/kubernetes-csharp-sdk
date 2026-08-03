using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ResourcePoolStatusRequestSpec defines the filters for the pool status request.
/// </summary>
public record IoK8SApiResourceV1Alpha3ResourcePoolStatusRequestSpec
{
    /// <summary>
    /// DefaultPartitionTypeAttribute optionally names a device attribute (by its fully qualified name, e.g. "gpu.example.com/profile") to use as the default grouping attribute for partitionable devices whose slice has not declared one themselves.
    /// <para>
    /// A slice's own PartitionTypeAttribute always takes precedence. This default applies only to devices whose slice does not declare one, so that a request can still get an accurate partitionSummary from a driver that has not been updated to declare it. When neither the slice nor this default names an attribute, a partitionable pool reports no partitionSummary.
    /// </para>
    /// <para>
    /// Must include the domain qualifier.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultPartitionTypeAttribute")]
    public string? DefaultPartitionTypeAttribute { get; init; }

    /// <summary>
    /// Driver specifies the DRA driver name to filter pools. Only pools from ResourceSlices with this driver will be included. Must be a DNS subdomain (e.g., "gpu.example.com").
    /// </summary>
    [JsonPropertyName("driver")]
    public required string Driver { get; init; }

    /// <summary>
    /// Limit optionally specifies the maximum number of pools to return in the status. If more pools match the filter criteria, the response will be truncated (i.e., len(status.pools) &lt; status.poolCount).
    /// <para>
    /// Default: 100 Minimum: 1 Maximum: 1000
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limit")]
    public int? Limit { get; init; }

    /// <summary>
    /// PoolName optionally filters to a specific pool name. If not specified, all pools from the specified driver are included. When specified, must be a non-empty valid resource pool name (DNS subdomains separated by "/").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("poolName")]
    public string? PoolName { get; init; }
}
