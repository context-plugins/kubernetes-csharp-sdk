using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchRbacAuthorizationV1ClusterRoleListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchRbacAuthorizationV1ClusterRoleListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchRbacAuthorizationV1ClusterRoleListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchRbacAuthorizationV1ClusterRoleListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchRbacAuthorizationV1ClusterRoleListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchRbacAuthorizationV1ClusterRoleListErrorResponse : IErrorResponse<WatchRbacAuthorizationV1ClusterRoleListError>
{
    public static WatchRbacAuthorizationV1ClusterRoleListErrorResponse Instance { get; } = new();

    private WatchRbacAuthorizationV1ClusterRoleListErrorResponse()
    {
    }

    public Task<WatchRbacAuthorizationV1ClusterRoleListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchRbacAuthorizationV1ClusterRoleListError.Create(response, ct);
}
