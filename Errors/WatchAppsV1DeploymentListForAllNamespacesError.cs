using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAppsV1DeploymentListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAppsV1DeploymentListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAppsV1DeploymentListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAppsV1DeploymentListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAppsV1DeploymentListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAppsV1DeploymentListForAllNamespacesErrorResponse : IErrorResponse<WatchAppsV1DeploymentListForAllNamespacesError>
{
    public static WatchAppsV1DeploymentListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchAppsV1DeploymentListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchAppsV1DeploymentListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchAppsV1DeploymentListForAllNamespacesError.Create(response, ct);
}
