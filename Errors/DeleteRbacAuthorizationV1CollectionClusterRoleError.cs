using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteRbacAuthorizationV1CollectionClusterRoleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteRbacAuthorizationV1CollectionClusterRoleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteRbacAuthorizationV1CollectionClusterRoleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteRbacAuthorizationV1CollectionClusterRoleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteRbacAuthorizationV1CollectionClusterRoleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteRbacAuthorizationV1CollectionClusterRoleErrorResponse : IErrorResponse<DeleteRbacAuthorizationV1CollectionClusterRoleError>
{
    public static DeleteRbacAuthorizationV1CollectionClusterRoleErrorResponse Instance { get; } = new();

    private DeleteRbacAuthorizationV1CollectionClusterRoleErrorResponse()
    {
    }

    public Task<DeleteRbacAuthorizationV1CollectionClusterRoleError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteRbacAuthorizationV1CollectionClusterRoleError.Create(response, ct);
}
