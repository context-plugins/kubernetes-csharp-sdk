using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// SecretEnvSource selects a Secret to populate the environment variables with.
/// <para>
/// The contents of the target Secret's Data field will represent the key-value pairs as environment variables.
/// </para>
/// </summary>
public record IoK8SApiCoreV1SecretEnvSource
{
    /// <summary>
    /// Name of the referent. This field is effectively required, but due to backwards compatibility is allowed to be empty. Instances of this type with an empty value here are almost certainly wrong. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/names/#names
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Specify whether the Secret must be defined
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optional")]
    public bool? Optional { get; init; }
}
