using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteEventsV1CollectionNamespacedEventError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteEventsV1CollectionNamespacedEventError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteEventsV1CollectionNamespacedEventError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteEventsV1CollectionNamespacedEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteEventsV1CollectionNamespacedEventError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteEventsV1CollectionNamespacedEventErrorResponse : IErrorResponse<DeleteEventsV1CollectionNamespacedEventError>
{
    public static DeleteEventsV1CollectionNamespacedEventErrorResponse Instance { get; } = new();

    private DeleteEventsV1CollectionNamespacedEventErrorResponse()
    {
    }

    public Task<DeleteEventsV1CollectionNamespacedEventError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteEventsV1CollectionNamespacedEventError.Create(response, ct);
}
