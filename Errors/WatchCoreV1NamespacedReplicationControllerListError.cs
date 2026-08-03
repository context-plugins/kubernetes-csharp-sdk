using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespacedReplicationControllerListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespacedReplicationControllerListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespacedReplicationControllerListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespacedReplicationControllerListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespacedReplicationControllerListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespacedReplicationControllerListErrorResponse : IErrorResponse<WatchCoreV1NamespacedReplicationControllerListError>
{
    public static WatchCoreV1NamespacedReplicationControllerListErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespacedReplicationControllerListErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespacedReplicationControllerListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCoreV1NamespacedReplicationControllerListError.Create(response, ct);
}
