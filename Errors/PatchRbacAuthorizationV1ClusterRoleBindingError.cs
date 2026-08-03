using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchRbacAuthorizationV1ClusterRoleBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchRbacAuthorizationV1ClusterRoleBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchRbacAuthorizationV1ClusterRoleBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchRbacAuthorizationV1ClusterRoleBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchRbacAuthorizationV1ClusterRoleBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchRbacAuthorizationV1ClusterRoleBindingErrorResponse : IErrorResponse<PatchRbacAuthorizationV1ClusterRoleBindingError>
{
    public static PatchRbacAuthorizationV1ClusterRoleBindingErrorResponse Instance { get; } = new();

    private PatchRbacAuthorizationV1ClusterRoleBindingErrorResponse()
    {
    }

    public Task<PatchRbacAuthorizationV1ClusterRoleBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchRbacAuthorizationV1ClusterRoleBindingError.Create(response, ct);
}
