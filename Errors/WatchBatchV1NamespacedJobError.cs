using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchBatchV1NamespacedJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchBatchV1NamespacedJobError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchBatchV1NamespacedJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchBatchV1NamespacedJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchBatchV1NamespacedJobError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchBatchV1NamespacedJobErrorResponse : IErrorResponse<WatchBatchV1NamespacedJobError>
{
    public static WatchBatchV1NamespacedJobErrorResponse Instance { get; } = new();

    private WatchBatchV1NamespacedJobErrorResponse()
    {
    }

    public Task<WatchBatchV1NamespacedJobError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchBatchV1NamespacedJobError.Create(response, ct);
}
