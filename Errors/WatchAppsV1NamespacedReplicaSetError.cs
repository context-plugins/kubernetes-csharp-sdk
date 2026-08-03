using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAppsV1NamespacedReplicaSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAppsV1NamespacedReplicaSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAppsV1NamespacedReplicaSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAppsV1NamespacedReplicaSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAppsV1NamespacedReplicaSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAppsV1NamespacedReplicaSetErrorResponse : IErrorResponse<WatchAppsV1NamespacedReplicaSetError>
{
    public static WatchAppsV1NamespacedReplicaSetErrorResponse Instance { get; } = new();

    private WatchAppsV1NamespacedReplicaSetErrorResponse()
    {
    }

    public Task<WatchAppsV1NamespacedReplicaSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchAppsV1NamespacedReplicaSetError.Create(response, ct);
}
