using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodCertificateRequestSpec describes the certificate request.  All fields are immutable after creation.
/// </summary>
public record IoK8SApiCertificatesV1Beta1PodCertificateRequestSpec
{
    /// <summary>
    /// maxExpirationSeconds is the maximum lifetime permitted for the certificate.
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
    /// nodeName is the name of the node the pod is assigned to.
    /// </summary>
    [JsonPropertyName("nodeName")]
    public required string NodeName { get; init; }

    /// <summary>
    /// nodeUID is the UID of the node the pod is assigned to.
    /// </summary>
    [JsonPropertyName("nodeUID")]
    public required string NodeUid { get; init; }

    /// <summary>
    /// The PKIX-serialized public key the signer will issue the certificate to.
    /// <para>
    /// The key must be one of RSA3072, RSA4096, ECDSAP256, ECDSAP384, ECDSAP521, or ED25519. Note that this list may be expanded in the future.
    /// </para>
    /// <para>
    /// Signer implementations do not need to support all key types supported by kube-apiserver and kubelet.  If a signer does not support the key type used for a given PodCertificateRequest, it must deny the request by setting a status.conditions entry with a type of "Denied" and a reason of "UnsupportedKeyType". It may also suggest a key type that it does support in the message field.
    /// </para>
    /// <para>
    /// Deprecated: This field is replaced by StubPKCS10Request. If StubPKCS10Request is set, this field must be empty.  Signer implementations should extract the public key from the StubPKCS10Request field.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pkixPublicKey")]
    public string? PkixPublicKey { get; init; }

    /// <summary>
    /// podName is the name of the pod into which the certificate will be mounted.
    /// </summary>
    [JsonPropertyName("podName")]
    public required string PodName { get; init; }

    /// <summary>
    /// podUID is the UID of the pod into which the certificate will be mounted.
    /// </summary>
    [JsonPropertyName("podUID")]
    public required string PodUid { get; init; }

    /// <summary>
    /// A proof that the requesting kubelet holds the private key corresponding to pkixPublicKey.
    /// <para>
    /// It is contructed by signing the ASCII bytes of the pod's UID using <c>pkixPublicKey</c>.
    /// </para>
    /// <para>
    /// kube-apiserver validates the proof of possession during creation of the PodCertificateRequest.
    /// </para>
    /// <para>
    /// If the key is an RSA key, then the signature is over the ASCII bytes of the pod UID, using RSASSA-PSS from RFC 8017 (as implemented by the golang function crypto/rsa.SignPSS with nil options).
    /// </para>
    /// <para>
    /// If the key is an ECDSA key, then the signature is as described by <see href="https://www.secg.org/sec1-v2.pdf">SEC 1, Version 2.0</see> (as implemented by the golang library function crypto/ecdsa.SignASN1)
    /// </para>
    /// <para>
    /// If the key is an ED25519 key, the the signature is as described by the <see href="https://ed25519.cr.yp.to/">ED25519 Specification</see> (as implemented by the golang library crypto/ed25519.Sign).
    /// </para>
    /// <para>
    /// Deprecated: This field is replaced by StubPKCS10Request. If StubPKCS10Request is set, this field must be empty.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("proofOfPossession")]
    public string? ProofOfPossession { get; init; }

    /// <summary>
    /// serviceAccountName is the name of the service account the pod is running as.
    /// </summary>
    [JsonPropertyName("serviceAccountName")]
    public required string ServiceAccountName { get; init; }

    /// <summary>
    /// serviceAccountUID is the UID of the service account the pod is running as.
    /// </summary>
    [JsonPropertyName("serviceAccountUID")]
    public required string ServiceAccountUid { get; init; }

    /// <summary>
    /// signerName indicates the requested signer.
    /// <para>
    /// All signer names beginning with <c>kubernetes.io</c> are reserved for use by the Kubernetes project.  There is currently one well-known signer documented by the Kubernetes project, <c>kubernetes.io/kube-apiserver-client-pod</c>, which will issue client certificates understood by kube-apiserver.  It is currently unimplemented.
    /// </para>
    /// </summary>
    [JsonPropertyName("signerName")]
    public required string SignerName { get; init; }

    /// <summary>
    /// A PKCS#10 certificate signing request (DER-serialized) generated by Kubelet using the subject private key.
    /// <para>
    /// Most signer implementations will ignore the contents of the CSR except to extract the subject public key. The API server automatically verifies the CSR signature during admission, so the signer does not need to repeat the verification.  CSRs generated by kubelet are completely empty.
    /// </para>
    /// <para>
    /// The subject public key must be one of RSA3072, RSA4096, ECDSAP256, ECDSAP384, ECDSAP521, or ED25519. Note that this list may be expanded in the future.
    /// </para>
    /// <para>
    /// Signer implementations do not need to support all key types supported by kube-apiserver and kubelet.  If a signer does not support the key type used for a given PodCertificateRequest, it must deny the request by setting a status.conditions entry with a type of "Denied" and a reason of "UnsupportedKeyType". It may also suggest a key type that it does support in the message field.
    /// </para>
    /// </summary>
    [JsonPropertyName("stubPKCS10Request")]
    public required string StubPkcs10Request { get; init; }

    /// <summary>
    /// unverifiedUserAnnotations allow pod authors to pass additional information to the signer implementation.  Kubernetes does not restrict or validate this metadata in any way.
    /// <para>
    /// Entries are subject to the same validation as object metadata annotations, with the addition that all keys must be domain-prefixed. No restrictions are placed on values, except an overall size limitation on the entire field.
    /// </para>
    /// <para>
    /// Signers should document the keys and values they support.  Signers should deny requests that contain keys they do not recognize.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unverifiedUserAnnotations")]
    public IReadOnlyDictionary<string, string>? UnverifiedUserAnnotations { get; init; }
}
