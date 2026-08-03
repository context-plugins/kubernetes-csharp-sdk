using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchBatchV1JobListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchBatchV1JobListForAllNamespacesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchBatchV1JobListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchBatchV1JobListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchBatchV1JobListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchBatchV1JobListForAllNamespacesErrorResponse : IErrorResponse<WatchBatchV1JobListForAllNamespacesError>
{
    public static WatchBatchV1JobListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchBatchV1JobListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchBatchV1JobListForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchBatchV1JobListForAllNamespacesError.Create(response, ct);
}
