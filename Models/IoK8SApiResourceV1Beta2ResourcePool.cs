using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ResourcePool describes the pool that ResourceSlices belong to.
/// </summary>
public record IoK8SApiResourceV1Beta2ResourcePool
{
    /// <summary>
    /// Generation tracks the change in a pool over time. Whenever a driver changes something about one or more of the resources in a pool, it must change the generation in all ResourceSlices which are part of that pool. Consumers of ResourceSlices should only consider resources from the pool with the highest generation number. The generation may be reset by drivers, which should be fine for consumers, assuming that all ResourceSlices in a pool are updated to match or deleted.
    /// <para>
    /// Combined with ResourceSliceCount, this mechanism enables consumers to detect pools which are comprised of multiple ResourceSlices and are in an incomplete state.
    /// </para>
    /// </summary>
    [JsonPropertyName("generation")]
    public required long Generation { get; init; }

    /// <summary>
    /// Name is used to identify the pool. For node-local devices, this is often the node name, but this is not required. A field selector can be used to list only ResourceSlice objects belonging to a certain pool.
    /// <para>
    /// It must not be longer than 253 characters and must consist of one or more DNS sub-domains separated by slashes. This field is immutable.
    /// </para>
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// ResourceSliceCount is the total number of ResourceSlices in the pool at this generation number. Must be greater than zero.
    /// <para>
    /// Consumers can use this to check whether they have seen all ResourceSlices belonging to the same pool.
    /// </para>
    /// </summary>
    [JsonPropertyName("resourceSliceCount")]
    public required long ResourceSliceCount { get; init; }
}
