using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateRbacAuthorizationV1ClusterRoleBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateRbacAuthorizationV1ClusterRoleBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateRbacAuthorizationV1ClusterRoleBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateRbacAuthorizationV1ClusterRoleBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateRbacAuthorizationV1ClusterRoleBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateRbacAuthorizationV1ClusterRoleBindingErrorResponse : IErrorResponse<CreateRbacAuthorizationV1ClusterRoleBindingError>
{
    public static CreateRbacAuthorizationV1ClusterRoleBindingErrorResponse Instance { get; } = new();

    private CreateRbacAuthorizationV1ClusterRoleBindingErrorResponse()
    {
    }

    public Task<CreateRbacAuthorizationV1ClusterRoleBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateRbacAuthorizationV1ClusterRoleBindingError.Create(response, ct);
}
