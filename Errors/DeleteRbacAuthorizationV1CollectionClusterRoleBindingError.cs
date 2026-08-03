using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteRbacAuthorizationV1CollectionClusterRoleBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteRbacAuthorizationV1CollectionClusterRoleBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteRbacAuthorizationV1CollectionClusterRoleBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteRbacAuthorizationV1CollectionClusterRoleBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteRbacAuthorizationV1CollectionClusterRoleBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteRbacAuthorizationV1CollectionClusterRoleBindingErrorResponse : IErrorResponse<DeleteRbacAuthorizationV1CollectionClusterRoleBindingError>
{
    public static DeleteRbacAuthorizationV1CollectionClusterRoleBindingErrorResponse Instance { get; } = new();

    private DeleteRbacAuthorizationV1CollectionClusterRoleBindingErrorResponse()
    {
    }

    public Task<DeleteRbacAuthorizationV1CollectionClusterRoleBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteRbacAuthorizationV1CollectionClusterRoleBindingError.Create(response, ct);
}
