using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateRbacAuthorizationV1NamespacedRoleBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateRbacAuthorizationV1NamespacedRoleBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateRbacAuthorizationV1NamespacedRoleBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateRbacAuthorizationV1NamespacedRoleBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateRbacAuthorizationV1NamespacedRoleBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateRbacAuthorizationV1NamespacedRoleBindingErrorResponse : IErrorResponse<CreateRbacAuthorizationV1NamespacedRoleBindingError>
{
    public static CreateRbacAuthorizationV1NamespacedRoleBindingErrorResponse Instance { get; } = new();

    private CreateRbacAuthorizationV1NamespacedRoleBindingErrorResponse()
    {
    }

    public Task<CreateRbacAuthorizationV1NamespacedRoleBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateRbacAuthorizationV1NamespacedRoleBindingError.Create(response, ct);
}
