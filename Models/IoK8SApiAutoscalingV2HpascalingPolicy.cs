using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// HPAScalingPolicy is a single policy which must hold true for a specified past interval.
/// </summary>
public record IoK8SApiAutoscalingV2HpascalingPolicy
{
    /// <summary>
    /// periodSeconds specifies the window of time for which the policy should hold true. PeriodSeconds must be greater than zero and less than or equal to 1800 (30 min).
    /// </summary>
    [JsonPropertyName("periodSeconds")]
    public required int PeriodSeconds { get; init; }

    /// <summary>
    /// type is used to specify the scaling policy.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>
    /// value contains the amount of change which is permitted by the policy. It must be greater than zero
    /// </summary>
    [JsonPropertyName("value")]
    public required int Value { get; init; }
}
