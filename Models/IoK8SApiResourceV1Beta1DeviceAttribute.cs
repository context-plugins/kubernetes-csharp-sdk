using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeviceAttribute must have exactly one field set.
/// </summary>
public record IoK8SApiResourceV1Beta1DeviceAttribute
{
    /// <summary>
    /// BoolValue is a true/false value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bool")]
    public bool? Bool { get; init; }

    /// <summary>
    /// BoolValues is a non-empty list of true/false values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bools")]
    public IReadOnlyList<bool>? Bools { get; init; }

    /// <summary>
    /// IntValue is a number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("int")]
    public long? Int { get; init; }

    /// <summary>
    /// IntValues is a non-empty list of numbers.
    /// <para>
    /// This is an alpha field and requires enabling the DRAListTypeAttributes feature gate.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ints")]
    public IReadOnlyList<long>? Ints { get; init; }

    /// <summary>
    /// StringValue is a string. Must not be longer than 64 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("string")]
    public string? String { get; init; }

    /// <summary>
    /// StringValues is a non-empty list of strings. Each string must not be longer than 64 characters.
    /// <para>
    /// This is an alpha field and requires enabling the DRAListTypeAttributes feature gate.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strings")]
    public IReadOnlyList<string>? Strings { get; init; }

    /// <summary>
    /// VersionValue is a semantic version according to semver.org spec 2.0.0. Must not be longer than 64 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    /// <summary>
    /// VersionValues is a non-empty list of semantic versions according to semver.org spec 2.0.0. Each version string must not be longer than 64 characters.
    /// <para>
    /// This is an alpha field and requires enabling the DRAListTypeAttributes feature gate.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("versions")]
    public IReadOnlyList<string>? Versions { get; init; }
}
