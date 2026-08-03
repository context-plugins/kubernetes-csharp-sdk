using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAppsV1NamespacedReplicaSetListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAppsV1NamespacedReplicaSetListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAppsV1NamespacedReplicaSetListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAppsV1NamespacedReplicaSetListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAppsV1NamespacedReplicaSetListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAppsV1NamespacedReplicaSetListErrorResponse : IErrorResponse<WatchAppsV1NamespacedReplicaSetListError>
{
    public static WatchAppsV1NamespacedReplicaSetListErrorResponse Instance { get; } = new();

    private WatchAppsV1NamespacedReplicaSetListErrorResponse()
    {
    }

    public Task<WatchAppsV1NamespacedReplicaSetListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchAppsV1NamespacedReplicaSetListError.Create(response, ct);
}
