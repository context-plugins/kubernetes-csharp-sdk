using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListEventsV1NamespacedEventError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListEventsV1NamespacedEventError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListEventsV1NamespacedEventError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListEventsV1NamespacedEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListEventsV1NamespacedEventError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListEventsV1NamespacedEventErrorResponse : IErrorResponse<ListEventsV1NamespacedEventError>
{
    public static ListEventsV1NamespacedEventErrorResponse Instance { get; } = new();

    private ListEventsV1NamespacedEventErrorResponse()
    {
    }

    public Task<ListEventsV1NamespacedEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListEventsV1NamespacedEventError.Create(response, ct);
}
