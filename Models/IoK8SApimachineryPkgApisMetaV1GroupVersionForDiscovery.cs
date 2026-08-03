using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// GroupVersion contains the "group/version" and "version" string of a version. It is made a struct to keep extensibility.
/// </summary>
public record IoK8SApimachineryPkgApisMetaV1GroupVersionForDiscovery
{
    /// <summary>
    /// groupVersion specifies the API group and version in the form "group/version"
    /// </summary>
    [JsonPropertyName("groupVersion")]
    public required string GroupVersion { get; init; }

    /// <summary>
    /// version specifies the version in the form of "version". This is to save the clients the trouble of splitting the GroupVersion.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version { get; init; }
}
