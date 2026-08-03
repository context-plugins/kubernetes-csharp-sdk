using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoordinationV1LeaseListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoordinationV1LeaseListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoordinationV1LeaseListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoordinationV1LeaseListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoordinationV1LeaseListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoordinationV1LeaseListForAllNamespacesErrorResponse : IErrorResponse<WatchCoordinationV1LeaseListForAllNamespacesError>
{
    public static WatchCoordinationV1LeaseListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchCoordinationV1LeaseListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchCoordinationV1LeaseListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCoordinationV1LeaseListForAllNamespacesError.Create(response, ct);
}
