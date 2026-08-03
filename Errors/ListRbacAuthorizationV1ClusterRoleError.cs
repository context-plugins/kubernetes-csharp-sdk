using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListRbacAuthorizationV1ClusterRoleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListRbacAuthorizationV1ClusterRoleError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListRbacAuthorizationV1ClusterRoleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListRbacAuthorizationV1ClusterRoleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListRbacAuthorizationV1ClusterRoleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListRbacAuthorizationV1ClusterRoleErrorResponse : IErrorResponse<ListRbacAuthorizationV1ClusterRoleError>
{
    public static ListRbacAuthorizationV1ClusterRoleErrorResponse Instance { get; } = new();

    private ListRbacAuthorizationV1ClusterRoleErrorResponse()
    {
    }

    public Task<ListRbacAuthorizationV1ClusterRoleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListRbacAuthorizationV1ClusterRoleError.Create(response, ct);
}
