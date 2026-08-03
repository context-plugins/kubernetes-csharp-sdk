using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ClientIPConfig represents the configurations of Client IP based session affinity.
/// </summary>
public record IoK8SApiCoreV1ClientIpconfig
{
    /// <summary>
    /// timeoutSeconds specifies the seconds of ClientIP type session sticky time. The value must be &gt;0 &amp;&amp; &lt;=86400(for 1 day) if ServiceAffinity == "ClientIP". Default value is 10800(for 3 hours).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutSeconds")]
    public int? TimeoutSeconds { get; init; }
}
