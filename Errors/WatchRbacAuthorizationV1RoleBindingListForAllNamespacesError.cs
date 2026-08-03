using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchRbacAuthorizationV1RoleBindingListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchRbacAuthorizationV1RoleBindingListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchRbacAuthorizationV1RoleBindingListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchRbacAuthorizationV1RoleBindingListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchRbacAuthorizationV1RoleBindingListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchRbacAuthorizationV1RoleBindingListForAllNamespacesErrorResponse : IErrorResponse<WatchRbacAuthorizationV1RoleBindingListForAllNamespacesError>
{
    public static WatchRbacAuthorizationV1RoleBindingListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchRbacAuthorizationV1RoleBindingListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchRbacAuthorizationV1RoleBindingListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchRbacAuthorizationV1RoleBindingListForAllNamespacesError.Create(response, ct);
}
