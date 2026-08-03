using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ResourceHealth represents the health of a resource. It has the latest device health information. This is a part of KEP https://kep.k8s.io/4680.
/// </summary>
public record IoK8SApiCoreV1ResourceHealth
{
    /// <summary>
    /// Health of the resource. can be one of:
    ///  - Healthy: operates as normal
    ///  - Unhealthy: reported unhealthy. We consider this a temporary health issue
    ///               since we do not have a mechanism today to distinguish
    ///               temporary and permanent issues.
    ///  - Unknown: The status cannot be determined.
    ///             For example, Device Plugin got unregistered and hasn't been re-registered since.
    /// <para>
    /// In future we may want to introduce the PermanentlyUnhealthy Status.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("health")]
    public string? Health { get; init; }

    /// <summary>
    /// Message provides human-readable context for Health (e.g. "ECC error count exceeded threshold"). This field is populated by the kubelet when ResourceHealthStatusMessage is enabled if the DRA plugin returns a message, and is null otherwise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// ResourceID is the unique identifier of the resource. See the ResourceID type for more information.
    /// </summary>
    [JsonPropertyName("resourceID")]
    public required string ResourceId { get; init; }
}
