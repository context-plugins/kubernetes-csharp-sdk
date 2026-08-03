using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// StatefulSetPersistentVolumeClaimRetentionPolicy describes the policy used for PVCs created from the StatefulSet VolumeClaimTemplates.
/// </summary>
public record IoK8SApiAppsV1StatefulSetPersistentVolumeClaimRetentionPolicy
{
    /// <summary>
    /// WhenDeleted specifies what happens to PVCs created from StatefulSet VolumeClaimTemplates when the StatefulSet is deleted. The default policy of <c>Retain</c> causes PVCs to not be affected by StatefulSet deletion. The <c>Delete</c> policy causes those PVCs to be deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("whenDeleted")]
    public string? WhenDeleted { get; init; }

    /// <summary>
    /// WhenScaled specifies what happens to PVCs created from StatefulSet VolumeClaimTemplates when the StatefulSet is scaled down. The default policy of <c>Retain</c> causes PVCs to not be affected by a scaledown. The <c>Delete</c> policy causes the associated PVCs for any excess pods above the replica count to be deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("whenScaled")]
    public string? WhenScaled { get; init; }
}
