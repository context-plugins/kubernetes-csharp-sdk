using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// SecretReference represents a Secret Reference. It has enough information to retrieve secret in any namespace
/// </summary>
public record IoK8SApiCoreV1SecretReference
{
    /// <summary>
    /// name is unique within a namespace to reference a secret resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// namespace defines the space within which the secret name must be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }
}
