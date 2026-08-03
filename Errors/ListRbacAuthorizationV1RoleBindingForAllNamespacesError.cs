using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListRbacAuthorizationV1RoleBindingForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListRbacAuthorizationV1RoleBindingForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListRbacAuthorizationV1RoleBindingForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListRbacAuthorizationV1RoleBindingForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListRbacAuthorizationV1RoleBindingForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListRbacAuthorizationV1RoleBindingForAllNamespacesErrorResponse : IErrorResponse<ListRbacAuthorizationV1RoleBindingForAllNamespacesError>
{
    public static ListRbacAuthorizationV1RoleBindingForAllNamespacesErrorResponse Instance { get; } = new();

    private ListRbacAuthorizationV1RoleBindingForAllNamespacesErrorResponse()
    {
    }

    public Task<ListRbacAuthorizationV1RoleBindingForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListRbacAuthorizationV1RoleBindingForAllNamespacesError.Create(response, ct);
}
