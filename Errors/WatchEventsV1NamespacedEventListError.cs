using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchEventsV1NamespacedEventListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchEventsV1NamespacedEventListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchEventsV1NamespacedEventListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchEventsV1NamespacedEventListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchEventsV1NamespacedEventListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchEventsV1NamespacedEventListErrorResponse : IErrorResponse<WatchEventsV1NamespacedEventListError>
{
    public static WatchEventsV1NamespacedEventListErrorResponse Instance { get; } = new();

    private WatchEventsV1NamespacedEventListErrorResponse()
    {
    }

    public Task<WatchEventsV1NamespacedEventListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchEventsV1NamespacedEventListError.Create(response, ct);
}
