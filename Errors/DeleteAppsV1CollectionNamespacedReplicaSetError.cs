using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAppsV1CollectionNamespacedReplicaSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAppsV1CollectionNamespacedReplicaSetError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAppsV1CollectionNamespacedReplicaSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAppsV1CollectionNamespacedReplicaSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAppsV1CollectionNamespacedReplicaSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAppsV1CollectionNamespacedReplicaSetErrorResponse : IErrorResponse<DeleteAppsV1CollectionNamespacedReplicaSetError>
{
    public static DeleteAppsV1CollectionNamespacedReplicaSetErrorResponse Instance { get; } = new();

    private DeleteAppsV1CollectionNamespacedReplicaSetErrorResponse()
    {
    }

    public Task<DeleteAppsV1CollectionNamespacedReplicaSetError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteAppsV1CollectionNamespacedReplicaSetError.Create(response, ct);
}
