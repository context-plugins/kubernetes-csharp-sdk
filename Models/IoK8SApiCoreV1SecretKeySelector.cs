using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// SecretKeySelector selects a key of a Secret.
/// </summary>
public record IoK8SApiCoreV1SecretKeySelector
{
    /// <summary>
    /// The key of the secret to select from.  Must be a valid secret key.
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
    /// Specify whether the Secret or its key must be defined
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optional")]
    public bool? Optional { get; init; }
}
