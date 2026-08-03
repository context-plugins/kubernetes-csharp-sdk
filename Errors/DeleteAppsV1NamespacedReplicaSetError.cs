using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAppsV1NamespacedReplicaSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAppsV1NamespacedReplicaSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAppsV1NamespacedReplicaSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAppsV1NamespacedReplicaSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAppsV1NamespacedReplicaSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAppsV1NamespacedReplicaSetErrorResponse : IErrorResponse<DeleteAppsV1NamespacedReplicaSetError>
{
    public static DeleteAppsV1NamespacedReplicaSetErrorResponse Instance { get; } = new();

    private DeleteAppsV1NamespacedReplicaSetErrorResponse()
    {
    }

    public Task<DeleteAppsV1NamespacedReplicaSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteAppsV1NamespacedReplicaSetError.Create(response, ct);
}
