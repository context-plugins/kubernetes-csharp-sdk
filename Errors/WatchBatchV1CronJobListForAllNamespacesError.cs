using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchBatchV1CronJobListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchBatchV1CronJobListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchBatchV1CronJobListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchBatchV1CronJobListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchBatchV1CronJobListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchBatchV1CronJobListForAllNamespacesErrorResponse : IErrorResponse<WatchBatchV1CronJobListForAllNamespacesError>
{
    public static WatchBatchV1CronJobListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchBatchV1CronJobListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchBatchV1CronJobListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchBatchV1CronJobListForAllNamespacesError.Create(response, ct);
}
