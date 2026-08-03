using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// AzureFile represents an Azure File Service mount on the host and bind mount to the pod.
/// </summary>
public record IoK8SApiCoreV1AzureFileVolumeSource
{
    /// <summary>
    /// readOnly defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }

    /// <summary>
    /// secretName is the  name of secret that contains Azure Storage Account Name and Key
    /// </summary>
    [JsonPropertyName("secretName")]
    public required string SecretName { get; init; }

    /// <summary>
    /// shareName is the azure share Name
    /// </summary>
    [JsonPropertyName("shareName")]
    public required string ShareName { get; init; }
}
