using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Selects a key from a ConfigMap.
/// </summary>
public record IoK8SApiCoreV1ConfigMapKeySelector
{
    /// <summary>
    /// The key to select from the ConfigMap's Data field. Keys in the BinaryData field are not currently propagated to container env vars.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key { get; init; }

    /// <summary>
    /// Name of the referent. This field is effectively required, but due to backwards compatibility is allowed to be empty. Instances of this type with an empty value here are almost certainly wrong. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/names/#names
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Specify whether the ConfigMap or its key must be defined
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optional")]
    public bool? Optional { get; init; }
}
