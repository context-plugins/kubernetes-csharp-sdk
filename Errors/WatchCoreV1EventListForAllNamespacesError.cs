using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1EventListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1EventListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1EventListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1EventListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1EventListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1EventListForAllNamespacesErrorResponse : IErrorResponse<WatchCoreV1EventListForAllNamespacesError>
{
    public static WatchCoreV1EventListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchCoreV1EventListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchCoreV1EventListForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoreV1EventListForAllNamespacesError.Create(response, ct);
}
