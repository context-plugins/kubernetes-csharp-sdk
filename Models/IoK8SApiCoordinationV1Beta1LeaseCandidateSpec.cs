using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// LeaseCandidateSpec is a specification of a Lease.
/// </summary>
public record IoK8SApiCoordinationV1Beta1LeaseCandidateSpec
{
    /// <summary>
    /// binaryVersion is the binary version. It must be in a semver format without leading <c>v</c>. This field is required.
    /// </summary>
    [JsonPropertyName("binaryVersion")]
    public required string BinaryVersion { get; init; }

    /// <summary>
    /// emulationVersion is the emulation version. It must be in a semver format without leading <c>v</c>. EmulationVersion must be less than or equal to BinaryVersion. This field is required when strategy is "OldestEmulationVersion"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emulationVersion")]
    public string? EmulationVersion { get; init; }

    /// <summary>
    /// leaseName is the name of the lease for which this candidate is contending. The limits on this field are the same as on Lease.name. Multiple lease candidates may reference the same Lease.name. This field is immutable.
    /// </summary>
    [JsonPropertyName("leaseName")]
    public required string LeaseName { get; init; }

    /// <summary>
    /// MicroTime is version of Time with microsecond level precision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pingTime")]
    public DateTimeOffset? PingTime { get; init; }

    /// <summary>
    /// MicroTime is version of Time with microsecond level precision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("renewTime")]
    public DateTimeOffset? RenewTime { get; init; }

    /// <summary>
    /// strategy is the strategy that coordinated leader election will use for picking the leader. If multiple candidates for the same Lease return different strategies, the strategy provided by the candidate with the latest BinaryVersion will be used. If there is still conflict, this is a user error and coordinated leader election will not operate the Lease until resolved.
    /// </summary>
    [JsonPropertyName("strategy")]
    public required string Strategy { get; init; }
}
