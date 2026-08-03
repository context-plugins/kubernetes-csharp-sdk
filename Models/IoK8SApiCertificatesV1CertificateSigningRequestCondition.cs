using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CertificateSigningRequestCondition describes a condition of a CertificateSigningRequest object
/// </summary>
public record IoK8SApiCertificatesV1CertificateSigningRequestCondition
{
    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastTransitionTime")]
    public DateTimeOffset? LastTransitionTime { get; init; }

    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdateTime")]
    public DateTimeOffset? LastUpdateTime { get; init; }

    /// <summary>
    /// message contains a human readable message with details about the request state
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// reason indicates a brief reason for the request state
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// status of the condition, one of True, False, Unknown. Approved, Denied, and Failed conditions may not be "False" or "Unknown".
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>
    /// type of the condition. Known conditions are "Approved", "Denied", and "Failed".
    /// <para>
    /// An "Approved" condition is added via the /approval subresource, indicating the request was approved and should be issued by the signer.
    /// </para>
    /// <para>
    /// A "Denied" condition is added via the /approval subresource, indicating the request was denied and should not be issued by the signer.
    /// </para>
    /// <para>
    /// A "Failed" condition is added via the /status subresource, indicating the signer failed to issue the certificate.
    /// </para>
    /// <para>
    /// Approved and Denied conditions are mutually exclusive. Approved, Denied, and Failed conditions cannot be removed once added.
    /// </para>
    /// <para>
    /// Only one condition of a given type is allowed.
    /// </para>
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
