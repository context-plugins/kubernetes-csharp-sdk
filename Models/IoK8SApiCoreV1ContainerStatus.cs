using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ContainerStatus contains details for the current status of this container.
/// </summary>
public record IoK8SApiCoreV1ContainerStatus
{
    /// <summary>
    /// AllocatedResources represents the compute resources allocated for this container by the node. Kubelet sets this value to Container.Resources.Requests upon successful pod admission and after successfully admitting desired pod resize.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allocatedResources")]
    public IReadOnlyDictionary<string, string>? AllocatedResources { get; init; }

    /// <summary>
    /// AllocatedResourcesStatus represents the status of various resources allocated for this Pod.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allocatedResourcesStatus")]
    public IReadOnlyList<IoK8SApiCoreV1ResourceStatus>? AllocatedResourcesStatus { get; init; }

    /// <summary>
    /// ContainerID is the ID of the container in the format '&lt;type&gt;://&lt;container_id&gt;'. Where type is a container runtime identifier, returned from Version call of CRI API (for example "containerd").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerID")]
    public string? ContainerId { get; init; }

    /// <summary>
    /// Image is the name of container image that the container is running. The container image may not match the image used in the PodSpec, as it may have been resolved by the runtime. More info: https://kubernetes.io/docs/concepts/containers/images.
    /// </summary>
    [JsonPropertyName("image")]
    public required string Image { get; init; }

    /// <summary>
    /// ImageID is the image ID of the container's image. The image ID may not match the image ID of the image used in the PodSpec, as it may have been resolved by the runtime.
    /// </summary>
    [JsonPropertyName("imageID")]
    public required string ImageId { get; init; }

    /// <summary>
    /// ContainerState holds a possible state of container. Only one of its members may be specified. If none of them is specified, the default one is ContainerStateWaiting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastState")]
    public IoK8SApiCoreV1ContainerState? LastState { get; init; }

    /// <summary>
    /// Name is a DNS_LABEL representing the unique name of the container. Each container in a pod must have a unique name across all container types. Cannot be updated.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Ready specifies whether the container is currently passing its readiness check. The value will change as readiness probes keep executing. If no readiness probes are specified, this field defaults to true once the container is fully started (see Started field).
    /// <para>
    /// The value is typically used to determine whether a container is ready to accept traffic.
    /// </para>
    /// </summary>
    [JsonPropertyName("ready")]
    public required bool Ready { get; init; }

    /// <summary>
    /// ResourceRequirements describes the compute resource requirements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resources")]
    public IoK8SApiCoreV1ResourceRequirements? Resources { get; init; }

    /// <summary>
    /// RestartCount holds the number of times the container has been restarted. Kubelet makes an effort to always increment the value, but there are cases when the state may be lost due to node restarts and then the value may be reset to 0. The value is never negative.
    /// </summary>
    [JsonPropertyName("restartCount")]
    public required int RestartCount { get; init; }

    /// <summary>
    /// Started indicates whether the container has finished its postStart lifecycle hook and passed its startup probe. Initialized as false, becomes true after startupProbe is considered successful. Resets to false when the container is restarted, or if kubelet loses state temporarily. In both cases, startup probes will run again. Is always true when no startupProbe is defined and container is running and has passed the postStart lifecycle hook. The null value must be treated the same as false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("started")]
    public bool? Started { get; init; }

    /// <summary>
    /// ContainerState holds a possible state of container. Only one of its members may be specified. If none of them is specified, the default one is ContainerStateWaiting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public IoK8SApiCoreV1ContainerState? State { get; init; }

    /// <summary>
    /// StopSignal reports the effective stop signal for this container
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stopSignal")]
    public string? StopSignal { get; init; }

    /// <summary>
    /// ContainerUser represents user identity information
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public IoK8SApiCoreV1ContainerUser? User { get; init; }

    /// <summary>
    /// Status of volume mounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeMounts")]
    public IReadOnlyList<IoK8SApiCoreV1VolumeMountStatus>? VolumeMounts { get; init; }
}
