using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// SessionAffinityConfig represents the configurations of session affinity.
/// </summary>
public record IoK8SApiCoreV1SessionAffinityConfig
{
    /// <summary>
    /// ClientIPConfig represents the configurations of Client IP based session affinity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientIP")]
    public IoK8SApiCoreV1ClientIpconfig? ClientIp { get; init; }
}
