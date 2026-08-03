using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateRbacAuthorizationV1ClusterRoleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateRbacAuthorizationV1ClusterRoleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateRbacAuthorizationV1ClusterRoleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateRbacAuthorizationV1ClusterRoleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateRbacAuthorizationV1ClusterRoleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateRbacAuthorizationV1ClusterRoleErrorResponse : IErrorResponse<CreateRbacAuthorizationV1ClusterRoleError>
{
    public static CreateRbacAuthorizationV1ClusterRoleErrorResponse Instance { get; } = new();

    private CreateRbacAuthorizationV1ClusterRoleErrorResponse()
    {
    }

    public Task<CreateRbacAuthorizationV1ClusterRoleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateRbacAuthorizationV1ClusterRoleError.Create(response, ct);
}
