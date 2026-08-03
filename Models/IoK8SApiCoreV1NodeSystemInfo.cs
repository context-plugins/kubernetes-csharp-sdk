using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NodeSystemInfo is a set of ids/uuids to uniquely identify the node.
/// </summary>
public record IoK8SApiCoreV1NodeSystemInfo
{
    /// <summary>
    /// The Architecture reported by the node
    /// </summary>
    [JsonPropertyName("architecture")]
    public required string Architecture { get; init; }

    /// <summary>
    /// Boot ID reported by the node.
    /// </summary>
    [JsonPropertyName("bootID")]
    public required string BootId { get; init; }

    /// <summary>
    /// ContainerRuntime Version reported by the node through runtime remote API (e.g. containerd://1.4.2).
    /// </summary>
    [JsonPropertyName("containerRuntimeVersion")]
    public required string ContainerRuntimeVersion { get; init; }

    /// <summary>
    /// Kernel Version reported by the node from 'uname -r' (e.g. 3.16.0-0.bpo.4-amd64).
    /// </summary>
    [JsonPropertyName("kernelVersion")]
    public required string KernelVersion { get; init; }

    /// <summary>
    /// Deprecated: KubeProxy Version reported by the node.
    /// </summary>
    [JsonPropertyName("kubeProxyVersion")]
    public required string KubeProxyVersion { get; init; }

    /// <summary>
    /// Kubelet Version reported by the node.
    /// </summary>
    [JsonPropertyName("kubeletVersion")]
    public required string KubeletVersion { get; init; }

    /// <summary>
    /// MachineID reported by the node. For unique machine identification in the cluster this field is preferred. Learn more from man(5) machine-id: http://man7.org/linux/man-pages/man5/machine-id.5.html
    /// </summary>
    [JsonPropertyName("machineID")]
    public required string MachineId { get; init; }

    /// <summary>
    /// The Operating System reported by the node
    /// </summary>
    [JsonPropertyName("operatingSystem")]
    public required string OperatingSystem { get; init; }

    /// <summary>
    /// OS Image reported by the node from /etc/os-release (e.g. Debian GNU/Linux 7 (wheezy)).
    /// </summary>
    [JsonPropertyName("osImage")]
    public required string OsImage { get; init; }

    /// <summary>
    /// Whether the node is running in a user namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runningInUserNamespace")]
    public bool? RunningInUserNamespace { get; init; }

    /// <summary>
    /// NodeSwapStatus represents swap memory information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("swap")]
    public IoK8SApiCoreV1NodeSwapStatus? Swap { get; init; }

    /// <summary>
    /// SystemUUID reported by the node. For unique machine identification MachineID is preferred. This field is specific to Red Hat hosts https://access.redhat.com/documentation/en-us/red_hat_subscription_management/1/html/rhsm/uuid
    /// </summary>
    [JsonPropertyName("systemUUID")]
    public required string SystemUuid { get; init; }
}
