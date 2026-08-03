using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ServiceBackendPort is the service port being referenced.
/// </summary>
public record IoK8SApiNetworkingV1ServiceBackendPort
{
    /// <summary>
    /// name is the name of the port on the Service. This is a mutually exclusive setting with "Number".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// number is the numerical port number (e.g. 80) on the Service. This is a mutually exclusive setting with "Name".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("number")]
    public int? Number { get; init; }
}
