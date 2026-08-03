using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchRbacAuthorizationV1NamespacedRoleBindingListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchRbacAuthorizationV1NamespacedRoleBindingListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchRbacAuthorizationV1NamespacedRoleBindingListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchRbacAuthorizationV1NamespacedRoleBindingListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchRbacAuthorizationV1NamespacedRoleBindingListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchRbacAuthorizationV1NamespacedRoleBindingListErrorResponse : IErrorResponse<WatchRbacAuthorizationV1NamespacedRoleBindingListError>
{
    public static WatchRbacAuthorizationV1NamespacedRoleBindingListErrorResponse Instance { get; } = new();

    private WatchRbacAuthorizationV1NamespacedRoleBindingListErrorResponse()
    {
    }

    public Task<WatchRbacAuthorizationV1NamespacedRoleBindingListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchRbacAuthorizationV1NamespacedRoleBindingListError.Create(response, ct);
}
