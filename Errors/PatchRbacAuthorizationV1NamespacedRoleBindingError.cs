using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchRbacAuthorizationV1NamespacedRoleBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchRbacAuthorizationV1NamespacedRoleBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchRbacAuthorizationV1NamespacedRoleBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchRbacAuthorizationV1NamespacedRoleBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchRbacAuthorizationV1NamespacedRoleBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchRbacAuthorizationV1NamespacedRoleBindingErrorResponse : IErrorResponse<PatchRbacAuthorizationV1NamespacedRoleBindingError>
{
    public static PatchRbacAuthorizationV1NamespacedRoleBindingErrorResponse Instance { get; } = new();

    private PatchRbacAuthorizationV1NamespacedRoleBindingErrorResponse()
    {
    }

    public Task<PatchRbacAuthorizationV1NamespacedRoleBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchRbacAuthorizationV1NamespacedRoleBindingError.Create(response, ct);
}
