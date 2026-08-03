using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ContainerState holds a possible state of container. Only one of its members may be specified. If none of them is specified, the default one is ContainerStateWaiting.
/// </summary>
public record IoK8SApiCoreV1ContainerState
{
    /// <summary>
    /// ContainerStateRunning is a running state of a container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("running")]
    public IoK8SApiCoreV1ContainerStateRunning? Running { get; init; }

    /// <summary>
    /// ContainerStateTerminated is a terminated state of a container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terminated")]
    public IoK8SApiCoreV1ContainerStateTerminated? Terminated { get; init; }

    /// <summary>
    /// ContainerStateWaiting is a waiting state of a container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waiting")]
    public IoK8SApiCoreV1ContainerStateWaiting? Waiting { get; init; }
}
