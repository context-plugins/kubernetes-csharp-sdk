using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Represents a Flocker volume mounted by the Flocker agent. One and only one of datasetName and datasetUUID should be set. Flocker volumes do not support ownership management or SELinux relabeling.
/// </summary>
public record IoK8SApiCoreV1FlockerVolumeSource
{
    /// <summary>
    /// datasetName is Name of the dataset stored as metadata -&gt; name on the dataset for Flocker should be considered as deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datasetName")]
    public string? DatasetName { get; init; }

    /// <summary>
    /// datasetUUID is the UUID of the dataset. This is unique identifier of a Flocker dataset
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datasetUUID")]
    public string? DatasetUuid { get; init; }
}
