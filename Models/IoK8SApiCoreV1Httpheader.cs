using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// HTTPHeader describes a custom header to be used in HTTP probes
/// </summary>
public record IoK8SApiCoreV1Httpheader
{
    /// <summary>
    /// The header field name. This will be canonicalized upon output, so case-variant names will be understood as the same header.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// The header field value
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value { get; init; }
}
