using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Preconditions must be fulfilled before an operation (update, delete, etc.) is carried out.
/// </summary>
public record IoK8SApimachineryPkgApisMetaV1Preconditions
{
    /// <summary>
    /// Specifies the target ResourceVersion
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceVersion")]
    public string? ResourceVersion { get; init; }

    /// <summary>
    /// Specifies the target UID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uid")]
    public string? Uid { get; init; }
}
