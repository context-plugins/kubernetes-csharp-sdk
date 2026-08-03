using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateRbacAuthorizationV1NamespacedRoleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateRbacAuthorizationV1NamespacedRoleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateRbacAuthorizationV1NamespacedRoleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateRbacAuthorizationV1NamespacedRoleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateRbacAuthorizationV1NamespacedRoleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateRbacAuthorizationV1NamespacedRoleErrorResponse : IErrorResponse<CreateRbacAuthorizationV1NamespacedRoleError>
{
    public static CreateRbacAuthorizationV1NamespacedRoleErrorResponse Instance { get; } = new();

    private CreateRbacAuthorizationV1NamespacedRoleErrorResponse()
    {
    }

    public Task<CreateRbacAuthorizationV1NamespacedRoleError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateRbacAuthorizationV1NamespacedRoleError.Create(response, ct);
}
