using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// LeaseSpec is a specification of a Lease.
/// </summary>
public record IoK8SApiCoordinationV1LeaseSpec
{
    /// <summary>
    /// MicroTime is version of Time with microsecond level precision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acquireTime")]
    public DateTimeOffset? AcquireTime { get; init; }

    /// <summary>
    /// holderIdentity contains the identity of the holder of a current lease. If Coordinated Leader Election is used, the holder identity must be equal to the elected LeaseCandidate.metadata.name field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("holderIdentity")]
    public string? HolderIdentity { get; init; }

    /// <summary>
    /// leaseDurationSeconds is a duration that candidates for a lease need to wait to force acquire it. This is measured against the time of last observed renewTime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("leaseDurationSeconds")]
    public int? LeaseDurationSeconds { get; init; }

    /// <summary>
    /// leaseTransitions is the number of transitions of a lease between holders.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("leaseTransitions")]
    public int? LeaseTransitions { get; init; }

    /// <summary>
    /// preferredHolder signals to a lease holder that the lease has a more optimal holder and should be given up. This field can only be set if Strategy is also set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preferredHolder")]
    public string? PreferredHolder { get; init; }

    /// <summary>
    /// MicroTime is version of Time with microsecond level precision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("renewTime")]
    public DateTimeOffset? RenewTime { get; init; }

    /// <summary>
    /// strategy indicates the strategy for picking the leader for coordinated leader election. If the field is not specified, there is no active coordination for this lease. (Alpha) Using this field requires the CoordinatedLeaderElection feature gate to be enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strategy")]
    public string? Strategy { get; init; }
}
