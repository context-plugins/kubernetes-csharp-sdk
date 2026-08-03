using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// GroupResource specifies a Group and a Resource, but does not force a version.  This is useful for identifying concepts during lookup stages without having partially valid types
/// </summary>
public record IoK8SApimachineryPkgApisMetaV1GroupResource
{
    [JsonPropertyName("group")]
    public required string Group { get; init; }

    [JsonPropertyName("resource")]
    public required string Resource { get; init; }
}
