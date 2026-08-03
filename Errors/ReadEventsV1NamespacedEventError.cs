using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadEventsV1NamespacedEventError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadEventsV1NamespacedEventError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadEventsV1NamespacedEventError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadEventsV1NamespacedEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadEventsV1NamespacedEventError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadEventsV1NamespacedEventErrorResponse : IErrorResponse<ReadEventsV1NamespacedEventError>
{
    public static ReadEventsV1NamespacedEventErrorResponse Instance { get; } = new();

    private ReadEventsV1NamespacedEventErrorResponse()
    {
    }

    public Task<ReadEventsV1NamespacedEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadEventsV1NamespacedEventError.Create(response, ct);
}
