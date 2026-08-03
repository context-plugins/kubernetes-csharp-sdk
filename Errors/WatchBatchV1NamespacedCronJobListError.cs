using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchBatchV1NamespacedCronJobListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchBatchV1NamespacedCronJobListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchBatchV1NamespacedCronJobListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchBatchV1NamespacedCronJobListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchBatchV1NamespacedCronJobListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchBatchV1NamespacedCronJobListErrorResponse : IErrorResponse<WatchBatchV1NamespacedCronJobListError>
{
    public static WatchBatchV1NamespacedCronJobListErrorResponse Instance { get; } = new();

    private WatchBatchV1NamespacedCronJobListErrorResponse()
    {
    }

    public Task<WatchBatchV1NamespacedCronJobListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchBatchV1NamespacedCronJobListError.Create(response, ct);
}
