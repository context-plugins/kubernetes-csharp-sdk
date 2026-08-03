using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchRbacAuthorizationV1ClusterRoleBindingListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchRbacAuthorizationV1ClusterRoleBindingListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchRbacAuthorizationV1ClusterRoleBindingListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchRbacAuthorizationV1ClusterRoleBindingListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchRbacAuthorizationV1ClusterRoleBindingListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchRbacAuthorizationV1ClusterRoleBindingListErrorResponse : IErrorResponse<WatchRbacAuthorizationV1ClusterRoleBindingListError>
{
    public static WatchRbacAuthorizationV1ClusterRoleBindingListErrorResponse Instance { get; } = new();

    private WatchRbacAuthorizationV1ClusterRoleBindingListErrorResponse()
    {
    }

    public Task<WatchRbacAuthorizationV1ClusterRoleBindingListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchRbacAuthorizationV1ClusterRoleBindingListError.Create(response, ct);
}
