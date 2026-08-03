using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteRbacAuthorizationV1CollectionNamespacedRoleBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteRbacAuthorizationV1CollectionNamespacedRoleBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteRbacAuthorizationV1CollectionNamespacedRoleBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteRbacAuthorizationV1CollectionNamespacedRoleBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteRbacAuthorizationV1CollectionNamespacedRoleBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteRbacAuthorizationV1CollectionNamespacedRoleBindingErrorResponse : IErrorResponse<DeleteRbacAuthorizationV1CollectionNamespacedRoleBindingError>
{
    public static DeleteRbacAuthorizationV1CollectionNamespacedRoleBindingErrorResponse Instance { get; } = new();

    private DeleteRbacAuthorizationV1CollectionNamespacedRoleBindingErrorResponse()
    {
    }

    public Task<DeleteRbacAuthorizationV1CollectionNamespacedRoleBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteRbacAuthorizationV1CollectionNamespacedRoleBindingError.Create(response, ct);
}
