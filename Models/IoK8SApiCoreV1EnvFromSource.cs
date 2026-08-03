using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EnvFromSource represents the source of a set of ConfigMaps or Secrets
/// </summary>
public record IoK8SApiCoreV1EnvFromSource
{
    /// <summary>
    /// ConfigMapEnvSource selects a ConfigMap to populate the environment variables with.
    /// <para>
    /// The contents of the target ConfigMap's Data field will represent the key-value pairs as environment variables. Keys in the BinaryData field are not currently propagated to container env vars.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configMapRef")]
    public IoK8SApiCoreV1ConfigMapEnvSource? ConfigMapRef { get; init; }

    /// <summary>
    /// Optional text to prepend to the name of each environment variable. May consist of any printable ASCII characters except '='.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prefix")]
    public string? Prefix { get; init; }

    /// <summary>
    /// SecretEnvSource selects a Secret to populate the environment variables with.
    /// <para>
    /// The contents of the target Secret's Data field will represent the key-value pairs as environment variables.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretRef")]
    public IoK8SApiCoreV1SecretEnvSource? SecretRef { get; init; }
}
