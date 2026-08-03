using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ParamKind is a tuple of Group Kind and Version.
/// </summary>
public record IoK8SApiAdmissionregistrationV1Alpha1ParamKind
{
    /// <summary>
    /// apiVersion is the API group version the resources belong to. In format of "group/version". Required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiVersion")]
    public string? ApiVersion { get; init; }

    /// <summary>
    /// kind is the API kind the resources belong to. Required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kind")]
    public string? Kind { get; init; }
}
