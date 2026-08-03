using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodCertificateRequest encodes a pod requesting a certificate from a given signer.
/// <para>
/// Kubelets use this API to implement podCertificate projected volumes
/// </para>
/// </summary>
public record IoK8SApiCertificatesV1Beta1PodCertificateRequest
{
    /// <summary>
    /// APIVersion defines the versioned schema of this representation of an object. Servers should convert recognized schemas to the latest internal value, and may reject unrecognized values. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#resources
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiVersion")]
    public string? ApiVersion { get; init; }

    /// <summary>
    /// Kind is a string value representing the REST resource this object represents. Servers may infer this from the endpoint the client submits requests to. Cannot be updated. In CamelCase. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kind")]
    public string? Kind { get; init; }

    /// <summary>
    /// ObjectMeta is metadata that all persisted resources must have, which includes all objects users must create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IoK8SApimachineryPkgApisMetaV1ObjectMeta? Metadata { get; init; }

    /// <summary>
    /// PodCertificateRequestSpec describes the certificate request.  All fields are immutable after creation.
    /// </summary>
    [JsonPropertyName("spec")]
    public required IoK8SApiCertificatesV1Beta1PodCertificateRequestSpec Spec { get; init; }

    /// <summary>
    /// PodCertificateRequestStatus describes the status of the request, and holds the certificate data if the request is issued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public IoK8SApiCertificatesV1Beta1PodCertificateRequestStatus? Status { get; init; }
}
