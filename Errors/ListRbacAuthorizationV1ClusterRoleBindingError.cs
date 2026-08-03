using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListRbacAuthorizationV1ClusterRoleBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListRbacAuthorizationV1ClusterRoleBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListRbacAuthorizationV1ClusterRoleBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListRbacAuthorizationV1ClusterRoleBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListRbacAuthorizationV1ClusterRoleBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListRbacAuthorizationV1ClusterRoleBindingErrorResponse : IErrorResponse<ListRbacAuthorizationV1ClusterRoleBindingError>
{
    public static ListRbacAuthorizationV1ClusterRoleBindingErrorResponse Instance { get; } = new();

    private ListRbacAuthorizationV1ClusterRoleBindingErrorResponse()
    {
    }

    public Task<ListRbacAuthorizationV1ClusterRoleBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListRbacAuthorizationV1ClusterRoleBindingError.Create(response, ct);
}
