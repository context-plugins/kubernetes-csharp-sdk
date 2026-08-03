using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodCertificateProjection provides a private key and X.509 certificate in the pod filesystem.
/// </summary>
public record IoK8SApiCoreV1PodCertificateProjection
{
    /// <summary>
    /// Write the certificate chain at this path in the projected volume.
    /// <para>
    /// Most applications should use credentialBundlePath.  When using keyPath and certificateChainPath, your application needs to check that the key and leaf certificate are consistent, because it is possible to read the files mid-rotation.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateChainPath")]
    public string? CertificateChainPath { get; init; }

    /// <summary>
    /// Write the credential bundle at this path in the projected volume.
    /// <para>
    /// The credential bundle is a single file that contains multiple PEM blocks. The first PEM block is a PRIVATE KEY block, containing a PKCS#8 private key.
    /// </para>
    /// <para>
    /// The remaining blocks are CERTIFICATE blocks, containing the issued certificate chain from the signer (leaf and any intermediates).
    /// </para>
    /// <para>
    /// Using credentialBundlePath lets your Pod's application code make a single atomic read that retrieves a consistent key and certificate chain.  If you project them to separate files, your application code will need to additionally check that the leaf certificate was issued to the key.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialBundlePath")]
    public string? CredentialBundlePath { get; init; }

    /// <summary>
    /// Write the key at this path in the projected volume.
    /// <para>
    /// Most applications should use credentialBundlePath.  When using keyPath and certificateChainPath, your application needs to check that the key and leaf certificate are consistent, because it is possible to read the files mid-rotation.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keyPath")]
    public string? KeyPath { get; init; }

    /// <summary>
    /// The type of keypair Kubelet will generate for the pod.
    /// <para>
    /// Valid values are "RSA3072", "RSA4096", "ECDSAP256", "ECDSAP384", "ECDSAP521", and "ED25519".
    /// </para>
    /// </summary>
    [JsonPropertyName("keyType")]
    public required string KeyType { get; init; }

    /// <summary>
    /// maxExpirationSeconds is the maximum lifetime permitted for the certificate.
    /// <para>
    /// Kubelet copies this value verbatim into the PodCertificateRequests it generates for this projection.
    /// </para>
    /// <para>
    /// If omitted, kube-apiserver will set it to 86400(24 hours). kube-apiserver will reject values shorter than 3600 (1 hour).  The maximum allowable value is 7862400 (91 days).
    /// </para>
    /// <para>
    /// The signer implementation is then free to issue a certificate with any lifetime *shorter* than MaxExpirationSeconds, but no shorter than 3600 seconds (1 hour).  This constraint is enforced by kube-apiserver. <c>kubernetes.io</c> signers will never issue certificates with a lifetime longer than 24 hours.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxExpirationSeconds")]
    public int? MaxExpirationSeconds { get; init; }

    /// <summary>
    /// Kubelet's generated CSRs will be addressed to this signer.
    /// </summary>
    [JsonPropertyName("signerName")]
    public required string SignerName { get; init; }

    /// <summary>
    /// user is Optional: The owner UID of the created file. If specified, the item-level user field takes precedence over defaultUser. (Alpha) This field requires the AtomicWriteVolumeUserFields feature gate to be enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public long? User { get; init; }

    /// <summary>
    /// userAnnotations allow pod authors to pass additional information to the signer implementation.  Kubernetes does not restrict or validate this metadata in any way.
    /// <para>
    /// These values are copied verbatim into the <c>spec.unverifiedUserAnnotations</c> field of the PodCertificateRequest objects that Kubelet creates.
    /// </para>
    /// <para>
    /// Entries are subject to the same validation as object metadata annotations, with the addition that all keys must be domain-prefixed. No restrictions are placed on values, except an overall size limitation on the entire field.
    /// </para>
    /// <para>
    /// Signers should document the keys and values they support. Signers should deny requests that contain keys they do not recognize.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userAnnotations")]
    public IReadOnlyDictionary<string, string>? UserAnnotations { get; init; }
}
