using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Represents a Quobyte mount that lasts the lifetime of a pod. Quobyte volumes do not support ownership management or SELinux relabeling.
/// </summary>
public record IoK8SApiCoreV1QuobyteVolumeSource
{
    /// <summary>
    /// group to map volume access to Default is no group
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public string? Group { get; init; }

    /// <summary>
    /// readOnly here will force the Quobyte volume to be mounted with read-only permissions. Defaults to false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }

    /// <summary>
    /// registry represents a single or multiple Quobyte Registry services specified as a string as host:port pair (multiple entries are separated with commas) which acts as the central registry for volumes
    /// </summary>
    [JsonPropertyName("registry")]
    public required string Registry { get; init; }

    /// <summary>
    /// tenant owning the given Quobyte volume in the Backend Used with dynamically provisioned Quobyte volumes, value is set by the plugin
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tenant")]
    public string? Tenant { get; init; }

    /// <summary>
    /// user to map volume access to Defaults to serivceaccount user
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public string? User { get; init; }

    /// <summary>
    /// volume is a string that references an already created Quobyte volume by name.
    /// </summary>
    [JsonPropertyName("volume")]
    public required string Volume { get; init; }
}
