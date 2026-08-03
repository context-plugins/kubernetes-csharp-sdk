using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListRbacAuthorizationV1NamespacedRoleBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListRbacAuthorizationV1NamespacedRoleBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListRbacAuthorizationV1NamespacedRoleBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListRbacAuthorizationV1NamespacedRoleBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListRbacAuthorizationV1NamespacedRoleBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListRbacAuthorizationV1NamespacedRoleBindingErrorResponse : IErrorResponse<ListRbacAuthorizationV1NamespacedRoleBindingError>
{
    public static ListRbacAuthorizationV1NamespacedRoleBindingErrorResponse Instance { get; } = new();

    private ListRbacAuthorizationV1NamespacedRoleBindingErrorResponse()
    {
    }

    public Task<ListRbacAuthorizationV1NamespacedRoleBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListRbacAuthorizationV1NamespacedRoleBindingError.Create(response, ct);
}
