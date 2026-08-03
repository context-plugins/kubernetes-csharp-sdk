using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadRbacAuthorizationV1ClusterRoleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadRbacAuthorizationV1ClusterRoleError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadRbacAuthorizationV1ClusterRoleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadRbacAuthorizationV1ClusterRoleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadRbacAuthorizationV1ClusterRoleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadRbacAuthorizationV1ClusterRoleErrorResponse : IErrorResponse<ReadRbacAuthorizationV1ClusterRoleError>
{
    public static ReadRbacAuthorizationV1ClusterRoleErrorResponse Instance { get; } = new();

    private ReadRbacAuthorizationV1ClusterRoleErrorResponse()
    {
    }

    public Task<ReadRbacAuthorizationV1ClusterRoleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadRbacAuthorizationV1ClusterRoleError.Create(response, ct);
}
