using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// IngressClassSpec provides information about the class of an Ingress.
/// </summary>
public record IoK8SApiNetworkingV1IngressClassSpec
{
    /// <summary>
    /// controller refers to the name of the controller that should handle this class. This allows for different "flavors" that are controlled by the same controller. For example, you may have different parameters for the same implementing controller. This should be specified as a domain-prefixed path no more than 250 characters in length, e.g. "acme.io/ingress-controller". This field is immutable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controller")]
    public string? Controller { get; init; }

    /// <summary>
    /// IngressClassParametersReference identifies an API object. This can be used to specify a cluster or namespace-scoped resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IoK8SApiNetworkingV1IngressClassParametersReference? Parameters { get; init; }
}
