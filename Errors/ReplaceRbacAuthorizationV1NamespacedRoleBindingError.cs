using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceRbacAuthorizationV1NamespacedRoleBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceRbacAuthorizationV1NamespacedRoleBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceRbacAuthorizationV1NamespacedRoleBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceRbacAuthorizationV1NamespacedRoleBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceRbacAuthorizationV1NamespacedRoleBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceRbacAuthorizationV1NamespacedRoleBindingErrorResponse : IErrorResponse<ReplaceRbacAuthorizationV1NamespacedRoleBindingError>
{
    public static ReplaceRbacAuthorizationV1NamespacedRoleBindingErrorResponse Instance { get; } = new();

    private ReplaceRbacAuthorizationV1NamespacedRoleBindingErrorResponse()
    {
    }

    public Task<ReplaceRbacAuthorizationV1NamespacedRoleBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceRbacAuthorizationV1NamespacedRoleBindingError.Create(response, ct);
}
