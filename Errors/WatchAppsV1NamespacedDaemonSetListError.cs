using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAppsV1NamespacedDaemonSetListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAppsV1NamespacedDaemonSetListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAppsV1NamespacedDaemonSetListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAppsV1NamespacedDaemonSetListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAppsV1NamespacedDaemonSetListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAppsV1NamespacedDaemonSetListErrorResponse : IErrorResponse<WatchAppsV1NamespacedDaemonSetListError>
{
    public static WatchAppsV1NamespacedDaemonSetListErrorResponse Instance { get; } = new();

    private WatchAppsV1NamespacedDaemonSetListErrorResponse()
    {
    }

    public Task<WatchAppsV1NamespacedDaemonSetListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchAppsV1NamespacedDaemonSetListError.Create(response, ct);
}
