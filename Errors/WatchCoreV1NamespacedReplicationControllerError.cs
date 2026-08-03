using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespacedReplicationControllerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespacedReplicationControllerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespacedReplicationControllerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespacedReplicationControllerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespacedReplicationControllerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespacedReplicationControllerErrorResponse : IErrorResponse<WatchCoreV1NamespacedReplicationControllerError>
{
    public static WatchCoreV1NamespacedReplicationControllerErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespacedReplicationControllerErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespacedReplicationControllerError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCoreV1NamespacedReplicationControllerError.Create(response, ct);
}
