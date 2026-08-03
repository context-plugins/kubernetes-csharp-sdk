using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteEventsV1NamespacedEventError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteEventsV1NamespacedEventError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteEventsV1NamespacedEventError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteEventsV1NamespacedEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteEventsV1NamespacedEventError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteEventsV1NamespacedEventErrorResponse : IErrorResponse<DeleteEventsV1NamespacedEventError>
{
    public static DeleteEventsV1NamespacedEventErrorResponse Instance { get; } = new();

    private DeleteEventsV1NamespacedEventErrorResponse()
    {
    }

    public Task<DeleteEventsV1NamespacedEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteEventsV1NamespacedEventError.Create(response, ct);
}
