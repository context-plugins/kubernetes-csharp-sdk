using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoordinationV1CollectionNamespacedLeaseError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoordinationV1CollectionNamespacedLeaseError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoordinationV1CollectionNamespacedLeaseError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoordinationV1CollectionNamespacedLeaseError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoordinationV1CollectionNamespacedLeaseError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoordinationV1CollectionNamespacedLeaseErrorResponse : IErrorResponse<DeleteCoordinationV1CollectionNamespacedLeaseError>
{
    public static DeleteCoordinationV1CollectionNamespacedLeaseErrorResponse Instance { get; } = new();

    private DeleteCoordinationV1CollectionNamespacedLeaseErrorResponse()
    {
    }

    public Task<DeleteCoordinationV1CollectionNamespacedLeaseError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteCoordinationV1CollectionNamespacedLeaseError.Create(response, ct);
}
