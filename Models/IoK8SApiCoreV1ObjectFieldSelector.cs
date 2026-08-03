using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ObjectFieldSelector selects an APIVersioned field of an object.
/// </summary>
public record IoK8SApiCoreV1ObjectFieldSelector
{
    /// <summary>
    /// Version of the schema the FieldPath is written in terms of, defaults to "v1".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiVersion")]
    public string? ApiVersion { get; init; }

    /// <summary>
    /// Path of the field to select in the specified API version.
    /// </summary>
    [JsonPropertyName("fieldPath")]
    public required string FieldPath { get; init; }
}
