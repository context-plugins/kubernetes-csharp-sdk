using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Requester allows you to identify the entity, that requested the eviction of the target.
/// </summary>
public record IoK8SApiLifecycleV1Alpha1Requester
{
    /// <summary>
    /// intent specifies the action that should be taken for the specified target.
    /// <para>
    /// - Eviction means that the requester is interested in the eviction of the target. - Withdrawn means that the requester is no longer interested in the eviction of the target.
    ///   If all requesters' intents are withdrawn, the eviction will be canceled.
    ///   Cancellation consequences:
    ///   - Inactive responders will never run.
    ///   - Active responders are expected to cancel the eviction.
    ///   - Completed or Interrupted responders should not take any action.
    /// </para>
    /// </summary>
    [JsonPropertyName("intent")]
    public required string Intent { get; init; }

    /// <summary>
    /// name allows you to identify the entity, that requested the eviction of the target.
    /// <para>
    /// It must be a valid domain-prefixed key (such as "acme.io/foo"). This field must be unique for each requester. This field is required.
    /// </para>
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
