using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceRbacAuthorizationV1NamespacedRoleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceRbacAuthorizationV1NamespacedRoleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceRbacAuthorizationV1NamespacedRoleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceRbacAuthorizationV1NamespacedRoleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceRbacAuthorizationV1NamespacedRoleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceRbacAuthorizationV1NamespacedRoleErrorResponse : IErrorResponse<ReplaceRbacAuthorizationV1NamespacedRoleError>
{
    public static ReplaceRbacAuthorizationV1NamespacedRoleErrorResponse Instance { get; } = new();

    private ReplaceRbacAuthorizationV1NamespacedRoleErrorResponse()
    {
    }

    public Task<ReplaceRbacAuthorizationV1NamespacedRoleError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceRbacAuthorizationV1NamespacedRoleError.Create(response, ct);
}
