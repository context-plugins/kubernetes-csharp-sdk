using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// LifecycleHandler defines a specific action that should be taken in a lifecycle hook. One and only one of the fields, except TCPSocket must be specified.
/// </summary>
public record IoK8SApiCoreV1LifecycleHandler
{
    /// <summary>
    /// ExecAction describes a "run in container" action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exec")]
    public IoK8SApiCoreV1ExecAction? Exec { get; init; }

    /// <summary>
    /// HTTPGetAction describes an action based on HTTP Get requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("httpGet")]
    public IoK8SApiCoreV1HttpgetAction? HttpGet { get; init; }

    /// <summary>
    /// SleepAction describes a "sleep" action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sleep")]
    public IoK8SApiCoreV1SleepAction? Sleep { get; init; }

    /// <summary>
    /// TCPSocketAction describes an action based on opening a socket
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tcpSocket")]
    public IoK8SApiCoreV1TcpsocketAction? TcpSocket { get; init; }
}
