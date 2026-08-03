using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAppsV1DaemonSetListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAppsV1DaemonSetListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAppsV1DaemonSetListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAppsV1DaemonSetListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAppsV1DaemonSetListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAppsV1DaemonSetListForAllNamespacesErrorResponse : IErrorResponse<WatchAppsV1DaemonSetListForAllNamespacesError>
{
    public static WatchAppsV1DaemonSetListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchAppsV1DaemonSetListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchAppsV1DaemonSetListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchAppsV1DaemonSetListForAllNamespacesError.Create(response, ct);
}
