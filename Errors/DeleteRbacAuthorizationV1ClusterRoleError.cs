using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteRbacAuthorizationV1ClusterRoleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteRbacAuthorizationV1ClusterRoleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteRbacAuthorizationV1ClusterRoleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteRbacAuthorizationV1ClusterRoleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteRbacAuthorizationV1ClusterRoleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteRbacAuthorizationV1ClusterRoleErrorResponse : IErrorResponse<DeleteRbacAuthorizationV1ClusterRoleError>
{
    public static DeleteRbacAuthorizationV1ClusterRoleErrorResponse Instance { get; } = new();

    private DeleteRbacAuthorizationV1ClusterRoleErrorResponse()
    {
    }

    public Task<DeleteRbacAuthorizationV1ClusterRoleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteRbacAuthorizationV1ClusterRoleError.Create(response, ct);
}
