using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Lifecycle describes actions that the management system should take in response to container lifecycle events. For the PostStart and PreStop lifecycle handlers, management of the container blocks until the action is complete, unless the container process fails, in which case the handler is aborted.
/// </summary>
public record IoK8SApiCoreV1Lifecycle
{
    /// <summary>
    /// LifecycleHandler defines a specific action that should be taken in a lifecycle hook. One and only one of the fields, except TCPSocket must be specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("postStart")]
    public IoK8SApiCoreV1LifecycleHandler? PostStart { get; init; }

    /// <summary>
    /// LifecycleHandler defines a specific action that should be taken in a lifecycle hook. One and only one of the fields, except TCPSocket must be specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preStop")]
    public IoK8SApiCoreV1LifecycleHandler? PreStop { get; init; }

    /// <summary>
    /// StopSignal defines which signal will be sent to a container when it is being stopped. If not specified, the default is defined by the container runtime in use. StopSignal can only be set for Pods with a non-empty .spec.os.name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stopSignal")]
    public string? StopSignal { get; init; }
}
