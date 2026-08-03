using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchBatchV1NamespacedCronJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchBatchV1NamespacedCronJobError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchBatchV1NamespacedCronJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchBatchV1NamespacedCronJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchBatchV1NamespacedCronJobError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchBatchV1NamespacedCronJobErrorResponse : IErrorResponse<WatchBatchV1NamespacedCronJobError>
{
    public static WatchBatchV1NamespacedCronJobErrorResponse Instance { get; } = new();

    private WatchBatchV1NamespacedCronJobErrorResponse()
    {
    }

    public Task<WatchBatchV1NamespacedCronJobError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchBatchV1NamespacedCronJobError.Create(response, ct);
}
