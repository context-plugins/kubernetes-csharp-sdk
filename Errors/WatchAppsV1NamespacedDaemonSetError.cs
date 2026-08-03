using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAppsV1NamespacedDaemonSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAppsV1NamespacedDaemonSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAppsV1NamespacedDaemonSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAppsV1NamespacedDaemonSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAppsV1NamespacedDaemonSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAppsV1NamespacedDaemonSetErrorResponse : IErrorResponse<WatchAppsV1NamespacedDaemonSetError>
{
    public static WatchAppsV1NamespacedDaemonSetErrorResponse Instance { get; } = new();

    private WatchAppsV1NamespacedDaemonSetErrorResponse()
    {
    }

    public Task<WatchAppsV1NamespacedDaemonSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchAppsV1NamespacedDaemonSetError.Create(response, ct);
}
