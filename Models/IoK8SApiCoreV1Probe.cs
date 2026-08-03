using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Probe describes a health check to be performed against a container to determine whether it is alive or ready to receive traffic.
/// </summary>
public record IoK8SApiCoreV1Probe
{
    /// <summary>
    /// ExecAction describes a "run in container" action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exec")]
    public IoK8SApiCoreV1ExecAction? Exec { get; init; }

    /// <summary>
    /// Minimum consecutive failures for the probe to be considered failed after having succeeded. Defaults to 3. Minimum value is 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureThreshold")]
    public int? FailureThreshold { get; init; }

    /// <summary>
    /// GRPCAction specifies an action involving a GRPC service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grpc")]
    public IoK8SApiCoreV1Grpcaction? Grpc { get; init; }

    /// <summary>
    /// HTTPGetAction describes an action based on HTTP Get requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("httpGet")]
    public IoK8SApiCoreV1HttpgetAction? HttpGet { get; init; }

    /// <summary>
    /// Number of seconds after the container has started before liveness probes are initiated. More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle#container-probes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initialDelaySeconds")]
    public int? InitialDelaySeconds { get; init; }

    /// <summary>
    /// How often (in seconds) to perform the probe. Default to 10 seconds. Minimum value is 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("periodSeconds")]
    public int? PeriodSeconds { get; init; }

    /// <summary>
    /// Minimum consecutive successes for the probe to be considered successful after having failed. Defaults to 1. Must be 1 for liveness and startup. Minimum value is 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("successThreshold")]
    public int? SuccessThreshold { get; init; }

    /// <summary>
    /// TCPSocketAction describes an action based on opening a socket
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tcpSocket")]
    public IoK8SApiCoreV1TcpsocketAction? TcpSocket { get; init; }

    /// <summary>
    /// Optional duration in seconds the pod needs to terminate gracefully upon probe failure. The grace period is the duration in seconds after the processes running in the pod are sent a termination signal and the time when the processes are forcibly halted with a kill signal. Set this value longer than the expected cleanup time for your process. If this value is nil, the pod's terminationGracePeriodSeconds will be used. Otherwise, this value overrides the value provided by the pod spec. Value must be non-negative integer. The value zero indicates stop immediately via the kill signal (no opportunity to shut down). This is a beta field and requires enabling ProbeTerminationGracePeriod feature gate. Minimum value is 1. spec.terminationGracePeriodSeconds is used if unset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terminationGracePeriodSeconds")]
    public long? TerminationGracePeriodSeconds { get; init; }

    /// <summary>
    /// Number of seconds after which the probe times out. Defaults to 1 second. Minimum value is 1. More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle#container-probes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutSeconds")]
    public int? TimeoutSeconds { get; init; }
}
