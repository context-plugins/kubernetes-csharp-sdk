using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoordinationV1NamespacedLeaseListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoordinationV1NamespacedLeaseListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoordinationV1NamespacedLeaseListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoordinationV1NamespacedLeaseListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoordinationV1NamespacedLeaseListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoordinationV1NamespacedLeaseListErrorResponse : IErrorResponse<WatchCoordinationV1NamespacedLeaseListError>
{
    public static WatchCoordinationV1NamespacedLeaseListErrorResponse Instance { get; } = new();

    private WatchCoordinationV1NamespacedLeaseListErrorResponse()
    {
    }

    public Task<WatchCoordinationV1NamespacedLeaseListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoordinationV1NamespacedLeaseListError.Create(response, ct);
}
