using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EndpointConditions represents the current condition of an endpoint.
/// </summary>
public record IoK8SApiDiscoveryV1EndpointConditions
{
    /// <summary>
    /// ready indicates that this endpoint is ready to receive traffic, according to whatever system is managing the endpoint. A nil value should be interpreted as "true". In general, an endpoint should be marked ready if it is serving and not terminating, though this can be overridden in some cases, such as when the associated Service has set the publishNotReadyAddresses flag.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ready")]
    public bool? Ready { get; init; }

    /// <summary>
    /// serving indicates that this endpoint is able to receive traffic, according to whatever system is managing the endpoint. For endpoints backed by pods, the EndpointSlice controller will mark the endpoint as serving if the pod's Ready condition is True. A nil value should be interpreted as "true".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serving")]
    public bool? Serving { get; init; }

    /// <summary>
    /// terminating indicates that this endpoint is terminating. A nil value should be interpreted as "false".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terminating")]
    public bool? Terminating { get; init; }
}
