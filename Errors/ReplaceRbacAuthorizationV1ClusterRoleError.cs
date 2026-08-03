using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceRbacAuthorizationV1ClusterRoleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceRbacAuthorizationV1ClusterRoleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceRbacAuthorizationV1ClusterRoleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceRbacAuthorizationV1ClusterRoleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceRbacAuthorizationV1ClusterRoleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceRbacAuthorizationV1ClusterRoleErrorResponse : IErrorResponse<ReplaceRbacAuthorizationV1ClusterRoleError>
{
    public static ReplaceRbacAuthorizationV1ClusterRoleErrorResponse Instance { get; } = new();

    private ReplaceRbacAuthorizationV1ClusterRoleErrorResponse()
    {
    }

    public Task<ReplaceRbacAuthorizationV1ClusterRoleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceRbacAuthorizationV1ClusterRoleError.Create(response, ct);
}
