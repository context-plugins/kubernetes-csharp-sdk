using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ClusterTrustBundleSpec contains the signer and trust anchors.
/// </summary>
public record IoK8SApiCertificatesV1Beta1ClusterTrustBundleSpec
{
    /// <summary>
    /// signerName indicates the associated signer, if any.
    /// <para>
    /// In order to create or update a ClusterTrustBundle that sets signerName, you must have the following cluster-scoped permission: group=certificates.k8s.io resource=signers resourceName=&lt;the signer name&gt; verb=attest.
    /// </para>
    /// <para>
    /// If signerName is not empty, then the ClusterTrustBundle object must be named with the signer name as a prefix (translating slashes to colons). For example, for the signer name <c>example.com/foo</c>, valid ClusterTrustBundle object names include <c>example.com:foo:abc</c> and <c>example.com:foo:v1</c>.
    /// </para>
    /// <para>
    /// If signerName is empty, then the ClusterTrustBundle object's name must not have such a prefix.
    /// </para>
    /// <para>
    /// List/watch requests for ClusterTrustBundles can filter on this field using a <c>spec.signerName=NAME</c> field selector.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signerName")]
    public string? SignerName { get; init; }

    /// <summary>
    /// trustBundle contains the individual X.509 trust anchors for this bundle, as PEM bundle of PEM-wrapped, DER-formatted X.509 certificates.
    /// <para>
    /// The data must consist only of PEM certificate blocks that parse as valid X.509 certificates.  Each certificate must include a basic constraints extension with the CA bit set.  The API server will reject objects that contain duplicate certificates, or that use PEM block headers.
    /// </para>
    /// <para>
    /// Users of ClusterTrustBundles, including Kubelet, are free to reorder and deduplicate certificate blocks in this file according to their own logic, as well as to drop PEM block headers and inter-block data.
    /// </para>
    /// </summary>
    [JsonPropertyName("trustBundle")]
    public required string TrustBundle { get; init; }
}
