using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CronJobSpec describes how the job execution will look like and when it will actually run.
/// </summary>
public record IoK8SApiBatchV1CronJobSpec
{
    /// <summary>
    /// Specifies how to treat concurrent executions of a Job. Valid values are:
    /// <list type="bullet">
    ///   <item><description>"Allow" (default): allows CronJobs to run concurrently; - "Forbid": forbids concurrent runs, skipping next run if previous run hasn't finished yet; - "Replace": cancels currently running job and replaces it with a new one</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("concurrencyPolicy")]
    public string? ConcurrencyPolicy { get; init; }

    /// <summary>
    /// The number of failed finished jobs to retain. Value must be non-negative integer. Defaults to 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedJobsHistoryLimit")]
    public int? FailedJobsHistoryLimit { get; init; }

    /// <summary>
    /// JobTemplateSpec describes the data a Job should have when created from a template
    /// </summary>
    [JsonPropertyName("jobTemplate")]
    public required IoK8SApiBatchV1JobTemplateSpec JobTemplate { get; init; }

    /// <summary>
    /// The schedule in Cron format, see https://en.wikipedia.org/wiki/Cron.
    /// </summary>
    [JsonPropertyName("schedule")]
    public required string Schedule { get; init; }

    /// <summary>
    /// Optional deadline in seconds for starting the job if it misses scheduled time for any reason.  Missed jobs executions will be counted as failed ones.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startingDeadlineSeconds")]
    public long? StartingDeadlineSeconds { get; init; }

    /// <summary>
    /// The number of successful finished jobs to retain. Value must be non-negative integer. Defaults to 3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("successfulJobsHistoryLimit")]
    public int? SuccessfulJobsHistoryLimit { get; init; }

    /// <summary>
    /// This flag tells the controller to suspend subsequent executions, it does not apply to already started executions.  Defaults to false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suspend")]
    public bool? Suspend { get; init; }

    /// <summary>
    /// The time zone name for the given schedule, see https://en.wikipedia.org/wiki/List_of_tz_database_time_zones. If not specified, this will default to the time zone of the kube-controller-manager process. The set of valid time zone names and the time zone offset is loaded from the system-wide time zone database by the API server during CronJob validation and the controller manager during execution. If no system-wide time zone database can be found a bundled version of the database is used instead. If the time zone name becomes invalid during the lifetime of a CronJob or due to a change in host configuration, the controller will stop creating new new Jobs and will create a system event with the reason UnknownTimeZone. More information can be found in https://kubernetes.io/docs/concepts/workloads/controllers/cron-jobs/#time-zones
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeZone")]
    public string? TimeZone { get; init; }
}
