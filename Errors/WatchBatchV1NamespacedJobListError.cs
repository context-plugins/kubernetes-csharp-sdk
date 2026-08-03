using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchBatchV1NamespacedJobListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchBatchV1NamespacedJobListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchBatchV1NamespacedJobListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchBatchV1NamespacedJobListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchBatchV1NamespacedJobListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchBatchV1NamespacedJobListErrorResponse : IErrorResponse<WatchBatchV1NamespacedJobListError>
{
    public static WatchBatchV1NamespacedJobListErrorResponse Instance { get; } = new();

    private WatchBatchV1NamespacedJobListErrorResponse()
    {
    }

    public Task<WatchBatchV1NamespacedJobListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchBatchV1NamespacedJobListError.Create(response, ct);
}
