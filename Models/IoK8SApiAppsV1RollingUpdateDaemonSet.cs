using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Spec to control the desired behavior of daemon set rolling update.
/// </summary>
public record IoK8SApiAppsV1RollingUpdateDaemonSet
{
    /// <summary>
    /// IntOrString is a type that can hold an int32 or a string.  When used in JSON or YAML marshalling and unmarshalling, it produces or consumes the inner type.  This allows you to have, for example, a JSON field that can accept a name or number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxSurge")]
    public string? MaxSurge { get; init; }

    /// <summary>
    /// IntOrString is a type that can hold an int32 or a string.  When used in JSON or YAML marshalling and unmarshalling, it produces or consumes the inner type.  This allows you to have, for example, a JSON field that can accept a name or number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxUnavailable")]
    public string? MaxUnavailable { get; init; }
}
