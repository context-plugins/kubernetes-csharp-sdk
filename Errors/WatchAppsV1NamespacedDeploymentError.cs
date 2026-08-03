using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAppsV1NamespacedDeploymentError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAppsV1NamespacedDeploymentError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAppsV1NamespacedDeploymentError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAppsV1NamespacedDeploymentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAppsV1NamespacedDeploymentError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAppsV1NamespacedDeploymentErrorResponse : IErrorResponse<WatchAppsV1NamespacedDeploymentError>
{
    public static WatchAppsV1NamespacedDeploymentErrorResponse Instance { get; } = new();

    private WatchAppsV1NamespacedDeploymentErrorResponse()
    {
    }

    public Task<WatchAppsV1NamespacedDeploymentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchAppsV1NamespacedDeploymentError.Create(response, ct);
}
