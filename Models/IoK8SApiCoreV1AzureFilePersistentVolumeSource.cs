using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// AzureFile represents an Azure File Service mount on the host and bind mount to the pod.
/// </summary>
public record IoK8SApiCoreV1AzureFilePersistentVolumeSource
{
    /// <summary>
    /// readOnly defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }

    /// <summary>
    /// secretName is the name of secret that contains Azure Storage Account Name and Key
    /// </summary>
    [JsonPropertyName("secretName")]
    public required string SecretName { get; init; }

    /// <summary>
    /// secretNamespace is the namespace of the secret that contains Azure Storage Account Name and Key default is the same as the Pod
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretNamespace")]
    public string? SecretNamespace { get; init; }

    /// <summary>
    /// shareName is the azure Share Name
    /// </summary>
    [JsonPropertyName("shareName")]
    public required string ShareName { get; init; }
}
