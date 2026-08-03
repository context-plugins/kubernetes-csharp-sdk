using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Mutation specifies the CEL expression which is used to apply the Mutation.
/// </summary>
public record IoK8SApiAdmissionregistrationV1Alpha1Mutation
{
    /// <summary>
    /// ApplyConfiguration defines the desired configuration values of an object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applyConfiguration")]
    public IoK8SApiAdmissionregistrationV1Alpha1ApplyConfiguration? ApplyConfiguration { get; init; }

    /// <summary>
    /// JSONPatch defines a JSON Patch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jsonPatch")]
    public IoK8SApiAdmissionregistrationV1Alpha1Jsonpatch? JsonPatch { get; init; }

    /// <summary>
    /// patchType indicates the patch strategy used. Allowed values are "ApplyConfiguration" and "JSONPatch". Required.
    /// </summary>
    [JsonPropertyName("patchType")]
    public required string PatchType { get; init; }
}
