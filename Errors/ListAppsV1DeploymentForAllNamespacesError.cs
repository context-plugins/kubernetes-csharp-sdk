using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAppsV1DeploymentForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAppsV1DeploymentForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAppsV1DeploymentForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAppsV1DeploymentForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAppsV1DeploymentForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAppsV1DeploymentForAllNamespacesErrorResponse : IErrorResponse<ListAppsV1DeploymentForAllNamespacesError>
{
    public static ListAppsV1DeploymentForAllNamespacesErrorResponse Instance { get; } = new();

    private ListAppsV1DeploymentForAllNamespacesErrorResponse()
    {
    }

    public Task<ListAppsV1DeploymentForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListAppsV1DeploymentForAllNamespacesError.Create(response, ct);
}
