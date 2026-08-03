using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EvictionRequestSpec is a specification of an EvictionRequest.
/// </summary>
public record IoK8SApiLifecycleV1Alpha1EvictionRequestSpec
{
    /// <summary>
    /// intent specifies the action that should be taken for the specified target.
    /// <para>
    /// - Eviction means that the requester is interested in the eviction of the target. - Withdrawn means that the requester is no longer interested in the eviction of the target.
    ///   If all requesters' intents are withdrawn for a common target, the eviction will be canceled.
    ///   Cancellation consequences:
    ///   - Inactive responders will never run.
    ///   - Active responders are expected to cancel the eviction.
    ///   - Completed or Interrupted responders should not take any action.
    /// </para>
    /// </summary>
    [JsonPropertyName("intent")]
    public required string Intent { get; init; }

    /// <summary>
    /// requester allows you to identify the entity, that requested the eviction of the target.
    /// <para>
    /// It must be a valid domain-prefixed key (such as "acme.io/foo"). Domain names *.k8s.io and *.kubernetes.io are reserved. This field is required and immutable.
    /// </para>
    /// </summary>
    [JsonPropertyName("requester")]
    public required string Requester { get; init; }

    /// <summary>
    /// EvictionRequestTarget contains a reference to an object that should be evicted.
    /// </summary>
    [JsonPropertyName("target")]
    public required IoK8SApiLifecycleV1Alpha1EvictionRequestTarget Target { get; init; }
}
