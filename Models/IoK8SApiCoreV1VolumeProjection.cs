using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Projection that may be projected along with other supported volume types. Exactly one of these fields must be set.
/// </summary>
public record IoK8SApiCoreV1VolumeProjection
{
    /// <summary>
    /// ClusterTrustBundleProjection describes how to select a set of ClusterTrustBundle objects and project their contents into the pod filesystem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterTrustBundle")]
    public IoK8SApiCoreV1ClusterTrustBundleProjection? ClusterTrustBundle { get; init; }

    /// <summary>
    /// Adapts a ConfigMap into a projected volume.
    /// <para>
    /// The contents of the target ConfigMap's Data field will be presented in a projected volume as files using the keys in the Data field as the file names, unless the items element is populated with specific mappings of keys to paths. Note that this is identical to a configmap volume source without the default mode.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configMap")]
    public IoK8SApiCoreV1ConfigMapProjection? ConfigMap { get; init; }

    /// <summary>
    /// Represents downward API info for projecting into a projected volume. Note that this is identical to a downwardAPI volume source without the default mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("downwardAPI")]
    public IoK8SApiCoreV1DownwardApiprojection? DownwardApi { get; init; }

    /// <summary>
    /// PodCertificateProjection provides a private key and X.509 certificate in the pod filesystem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podCertificate")]
    public IoK8SApiCoreV1PodCertificateProjection? PodCertificate { get; init; }

    /// <summary>
    /// Adapts a secret into a projected volume.
    /// <para>
    /// The contents of the target Secret's Data field will be presented in a projected volume as files using the keys in the Data field as the file names. Note that this is identical to a secret volume source without the default mode.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secret")]
    public IoK8SApiCoreV1SecretProjection? Secret { get; init; }

    /// <summary>
    /// ServiceAccountTokenProjection represents a projected service account token volume. This projection can be used to insert a service account token into the pods runtime filesystem for use against APIs (Kubernetes API Server or otherwise).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAccountToken")]
    public IoK8SApiCoreV1ServiceAccountTokenProjection? ServiceAccountToken { get; init; }
}
