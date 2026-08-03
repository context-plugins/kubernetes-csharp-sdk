using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAppsV1NamespacedDeploymentListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAppsV1NamespacedDeploymentListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAppsV1NamespacedDeploymentListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAppsV1NamespacedDeploymentListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAppsV1NamespacedDeploymentListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAppsV1NamespacedDeploymentListErrorResponse : IErrorResponse<WatchAppsV1NamespacedDeploymentListError>
{
    public static WatchAppsV1NamespacedDeploymentListErrorResponse Instance { get; } = new();

    private WatchAppsV1NamespacedDeploymentListErrorResponse()
    {
    }

    public Task<WatchAppsV1NamespacedDeploymentListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchAppsV1NamespacedDeploymentListError.Create(response, ct);
}
