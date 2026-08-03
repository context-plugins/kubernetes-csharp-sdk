using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Info contains versioning information. how we'll want to distribute that information.
/// </summary>
public record IoK8SApimachineryPkgVersionInfo
{
    [JsonPropertyName("buildDate")]
    public required string BuildDate { get; init; }

    [JsonPropertyName("compiler")]
    public required string Compiler { get; init; }

    /// <summary>
    /// EmulationMajor is the major version of the emulation version
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emulationMajor")]
    public string? EmulationMajor { get; init; }

    /// <summary>
    /// EmulationMinor is the minor version of the emulation version
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emulationMinor")]
    public string? EmulationMinor { get; init; }

    [JsonPropertyName("gitCommit")]
    public required string GitCommit { get; init; }

    [JsonPropertyName("gitTreeState")]
    public required string GitTreeState { get; init; }

    [JsonPropertyName("gitVersion")]
    public required string GitVersion { get; init; }

    [JsonPropertyName("goVersion")]
    public required string GoVersion { get; init; }

    /// <summary>
    /// Major is the major version of the binary version
    /// </summary>
    [JsonPropertyName("major")]
    public required string Major { get; init; }

    /// <summary>
    /// MinCompatibilityMajor is the major version of the minimum compatibility version
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minCompatibilityMajor")]
    public string? MinCompatibilityMajor { get; init; }

    /// <summary>
    /// MinCompatibilityMinor is the minor version of the minimum compatibility version
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minCompatibilityMinor")]
    public string? MinCompatibilityMinor { get; init; }

    /// <summary>
    /// Minor is the minor version of the binary version
    /// </summary>
    [JsonPropertyName("minor")]
    public required string Minor { get; init; }

    [JsonPropertyName("platform")]
    public required string Platform { get; init; }
}
