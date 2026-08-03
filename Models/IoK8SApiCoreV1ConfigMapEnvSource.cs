using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ConfigMapEnvSource selects a ConfigMap to populate the environment variables with.
/// <para>
/// The contents of the target ConfigMap's Data field will represent the key-value pairs as environment variables. Keys in the BinaryData field are not currently propagated to container env vars.
/// </para>
/// </summary>
public record IoK8SApiCoreV1ConfigMapEnvSource
{
    /// <summary>
    /// Name of the referent. This field is effectively required, but due to backwards compatibility is allowed to be empty. Instances of this type with an empty value here are almost certainly wrong. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/names/#names
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Specify whether the ConfigMap must be defined
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optional")]
    public bool? Optional { get; init; }
}
