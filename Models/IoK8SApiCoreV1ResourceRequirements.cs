using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ResourceRequirements describes the compute resource requirements.
/// </summary>
public record IoK8SApiCoreV1ResourceRequirements
{
    /// <summary>
    /// Claims lists the names of resources, defined in spec.resourceClaims, that are used by this container.
    /// <para>
    /// This field depends on the DynamicResourceAllocation feature gate.
    /// </para>
    /// <para>
    /// This field is immutable. It can only be set for containers.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("claims")]
    public IReadOnlyList<IoK8SApiCoreV1ResourceClaim>? Claims { get; init; }

    /// <summary>
    /// Limits describes the maximum amount of compute resources allowed. More info: https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limits")]
    public IReadOnlyDictionary<string, string>? Limits { get; init; }

    /// <summary>
    /// Requests describes the minimum amount of compute resources required. If Requests is omitted for a container, it defaults to Limits if that is explicitly specified, otherwise to an implementation-defined value. Requests cannot exceed Limits. More info: https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requests")]
    public IReadOnlyDictionary<string, string>? Requests { get; init; }
}
