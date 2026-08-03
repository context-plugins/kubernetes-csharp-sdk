using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchRbacAuthorizationV1ClusterRoleBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchRbacAuthorizationV1ClusterRoleBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchRbacAuthorizationV1ClusterRoleBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchRbacAuthorizationV1ClusterRoleBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchRbacAuthorizationV1ClusterRoleBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchRbacAuthorizationV1ClusterRoleBindingErrorResponse : IErrorResponse<WatchRbacAuthorizationV1ClusterRoleBindingError>
{
    public static WatchRbacAuthorizationV1ClusterRoleBindingErrorResponse Instance { get; } = new();

    private WatchRbacAuthorizationV1ClusterRoleBindingErrorResponse()
    {
    }

    public Task<WatchRbacAuthorizationV1ClusterRoleBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchRbacAuthorizationV1ClusterRoleBindingError.Create(response, ct);
}
