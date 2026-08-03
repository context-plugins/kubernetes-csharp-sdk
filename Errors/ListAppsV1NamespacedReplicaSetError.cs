using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAppsV1NamespacedReplicaSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAppsV1NamespacedReplicaSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAppsV1NamespacedReplicaSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAppsV1NamespacedReplicaSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAppsV1NamespacedReplicaSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAppsV1NamespacedReplicaSetErrorResponse : IErrorResponse<ListAppsV1NamespacedReplicaSetError>
{
    public static ListAppsV1NamespacedReplicaSetErrorResponse Instance { get; } = new();

    private ListAppsV1NamespacedReplicaSetErrorResponse()
    {
    }

    public Task<ListAppsV1NamespacedReplicaSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListAppsV1NamespacedReplicaSetError.Create(response, ct);
}
