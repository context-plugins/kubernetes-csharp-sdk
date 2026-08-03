using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EnvVar represents an environment variable present in a Container.
/// </summary>
public record IoK8SApiCoreV1EnvVar
{
    /// <summary>
    /// Name of the environment variable. May consist of any printable ASCII characters except '='.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Variable references $(VAR_NAME) are expanded using the previously defined environment variables in the container and any service environment variables. If a variable cannot be resolved, the reference in the input string will be unchanged. Double $$ are reduced to a single $, which allows for escaping the $(VAR_NAME) syntax: i.e. "$$(VAR_NAME)" will produce the string literal "$(VAR_NAME)". Escaped references will never be expanded, regardless of whether the variable exists or not. Defaults to "".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public string? Value { get; init; }

    /// <summary>
    /// EnvVarSource represents a source for the value of an EnvVar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("valueFrom")]
    public IoK8SApiCoreV1EnvVarSource? ValueFrom { get; init; }
}
