using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceEventsV1NamespacedEventError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceEventsV1NamespacedEventError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceEventsV1NamespacedEventError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceEventsV1NamespacedEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceEventsV1NamespacedEventError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceEventsV1NamespacedEventErrorResponse : IErrorResponse<ReplaceEventsV1NamespacedEventError>
{
    public static ReplaceEventsV1NamespacedEventErrorResponse Instance { get; } = new();

    private ReplaceEventsV1NamespacedEventErrorResponse()
    {
    }

    public Task<ReplaceEventsV1NamespacedEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceEventsV1NamespacedEventError.Create(response, ct);
}
