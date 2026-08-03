using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EnvVarSource represents a source for the value of an EnvVar.
/// </summary>
public record IoK8SApiCoreV1EnvVarSource
{
    /// <summary>
    /// Selects a key from a ConfigMap.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configMapKeyRef")]
    public IoK8SApiCoreV1ConfigMapKeySelector? ConfigMapKeyRef { get; init; }

    /// <summary>
    /// ObjectFieldSelector selects an APIVersioned field of an object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldRef")]
    public IoK8SApiCoreV1ObjectFieldSelector? FieldRef { get; init; }

    /// <summary>
    /// FileKeySelector selects a key of the env file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileKeyRef")]
    public IoK8SApiCoreV1FileKeySelector? FileKeyRef { get; init; }

    /// <summary>
    /// ResourceFieldSelector represents container resources (cpu, memory) and their output format
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceFieldRef")]
    public IoK8SApiCoreV1ResourceFieldSelector? ResourceFieldRef { get; init; }

    /// <summary>
    /// SecretKeySelector selects a key of a Secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretKeyRef")]
    public IoK8SApiCoreV1SecretKeySelector? SecretKeyRef { get; init; }
}
