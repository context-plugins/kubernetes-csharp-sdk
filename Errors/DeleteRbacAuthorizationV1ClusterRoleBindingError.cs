using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteRbacAuthorizationV1ClusterRoleBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteRbacAuthorizationV1ClusterRoleBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteRbacAuthorizationV1ClusterRoleBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteRbacAuthorizationV1ClusterRoleBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteRbacAuthorizationV1ClusterRoleBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteRbacAuthorizationV1ClusterRoleBindingErrorResponse : IErrorResponse<DeleteRbacAuthorizationV1ClusterRoleBindingError>
{
    public static DeleteRbacAuthorizationV1ClusterRoleBindingErrorResponse Instance { get; } = new();

    private DeleteRbacAuthorizationV1ClusterRoleBindingErrorResponse()
    {
    }

    public Task<DeleteRbacAuthorizationV1ClusterRoleBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteRbacAuthorizationV1ClusterRoleBindingError.Create(response, ct);
}
