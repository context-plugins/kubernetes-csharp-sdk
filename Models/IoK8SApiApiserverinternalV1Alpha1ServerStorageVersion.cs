using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// An API server instance reports the version it can decode and the version it encodes objects to when persisting objects in the backend.
/// </summary>
public record IoK8SApiApiserverinternalV1Alpha1ServerStorageVersion
{
    /// <summary>
    /// apiServerID is the ID of the reporting API server.
    /// </summary>
    [JsonPropertyName("apiServerID")]
    public required string ApiServerId { get; init; }

    /// <summary>
    /// decodableVersions are the encoding versions the API server can handle to decode. The API server can decode objects encoded in these versions. The encodingVersion must be included in the decodableVersions.
    /// </summary>
    [JsonPropertyName("decodableVersions")]
    public required IReadOnlyList<string> DecodableVersions { get; init; }

    /// <summary>
    /// encodingVersion the API server encodes the object to when persisting it in the backend (e.g., etcd).
    /// </summary>
    [JsonPropertyName("encodingVersion")]
    public required string EncodingVersion { get; init; }

    /// <summary>
    /// servedVersions lists all versions the API server can serve. DecodableVersions must include all ServedVersions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("servedVersions")]
    public IReadOnlyList<string>? ServedVersions { get; init; }
}
