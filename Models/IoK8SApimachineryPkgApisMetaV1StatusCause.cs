using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// StatusCause provides more information about an api.Status failure, including cases when multiple errors are encountered.
/// </summary>
public record IoK8SApimachineryPkgApisMetaV1StatusCause
{
    /// <summary>
    /// The field of the resource that has caused this error, as named by its JSON serialization. May include dot and postfix notation for nested attributes. Arrays are zero-indexed.  Fields may appear more than once in an array of causes due to fields having multiple errors. Optional.
    /// <para>
    /// Examples:
    ///   "name" - the field "name" on the current resource
    ///   "items[0].name" - the field "name" on the first array entry in "items"
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("field")]
    public string? Field { get; init; }

    /// <summary>
    /// A human-readable description of the cause of the error.  This field may be presented as-is to a reader.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// A machine-readable description of the cause of the error. If this value is empty there is no information available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }
}
