using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchEventsV1EventListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchEventsV1EventListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchEventsV1EventListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchEventsV1EventListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchEventsV1EventListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchEventsV1EventListForAllNamespacesErrorResponse : IErrorResponse<WatchEventsV1EventListForAllNamespacesError>
{
    public static WatchEventsV1EventListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchEventsV1EventListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchEventsV1EventListForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchEventsV1EventListForAllNamespacesError.Create(response, ct);
}
