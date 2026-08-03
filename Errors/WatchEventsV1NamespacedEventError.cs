using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchEventsV1NamespacedEventError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchEventsV1NamespacedEventError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchEventsV1NamespacedEventError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchEventsV1NamespacedEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchEventsV1NamespacedEventError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchEventsV1NamespacedEventErrorResponse : IErrorResponse<WatchEventsV1NamespacedEventError>
{
    public static WatchEventsV1NamespacedEventErrorResponse Instance { get; } = new();

    private WatchEventsV1NamespacedEventErrorResponse()
    {
    }

    public Task<WatchEventsV1NamespacedEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchEventsV1NamespacedEventError.Create(response, ct);
}
