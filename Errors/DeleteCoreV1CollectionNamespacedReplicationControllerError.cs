using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1CollectionNamespacedReplicationControllerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1CollectionNamespacedReplicationControllerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1CollectionNamespacedReplicationControllerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1CollectionNamespacedReplicationControllerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1CollectionNamespacedReplicationControllerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1CollectionNamespacedReplicationControllerErrorResponse : IErrorResponse<DeleteCoreV1CollectionNamespacedReplicationControllerError>
{
    public static DeleteCoreV1CollectionNamespacedReplicationControllerErrorResponse Instance { get; } = new();

    private DeleteCoreV1CollectionNamespacedReplicationControllerErrorResponse()
    {
    }

    public Task<DeleteCoreV1CollectionNamespacedReplicationControllerError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteCoreV1CollectionNamespacedReplicationControllerError.Create(response, ct);
}
