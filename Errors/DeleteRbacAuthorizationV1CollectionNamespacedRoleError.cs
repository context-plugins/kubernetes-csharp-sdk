using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteRbacAuthorizationV1CollectionNamespacedRoleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteRbacAuthorizationV1CollectionNamespacedRoleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteRbacAuthorizationV1CollectionNamespacedRoleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteRbacAuthorizationV1CollectionNamespacedRoleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteRbacAuthorizationV1CollectionNamespacedRoleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteRbacAuthorizationV1CollectionNamespacedRoleErrorResponse : IErrorResponse<DeleteRbacAuthorizationV1CollectionNamespacedRoleError>
{
    public static DeleteRbacAuthorizationV1CollectionNamespacedRoleErrorResponse Instance { get; } = new();

    private DeleteRbacAuthorizationV1CollectionNamespacedRoleErrorResponse()
    {
    }

    public Task<DeleteRbacAuthorizationV1CollectionNamespacedRoleError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteRbacAuthorizationV1CollectionNamespacedRoleError.Create(response, ct);
}
