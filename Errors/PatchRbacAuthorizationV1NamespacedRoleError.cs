using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchRbacAuthorizationV1NamespacedRoleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchRbacAuthorizationV1NamespacedRoleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchRbacAuthorizationV1NamespacedRoleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchRbacAuthorizationV1NamespacedRoleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchRbacAuthorizationV1NamespacedRoleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchRbacAuthorizationV1NamespacedRoleErrorResponse : IErrorResponse<PatchRbacAuthorizationV1NamespacedRoleError>
{
    public static PatchRbacAuthorizationV1NamespacedRoleErrorResponse Instance { get; } = new();

    private PatchRbacAuthorizationV1NamespacedRoleErrorResponse()
    {
    }

    public Task<PatchRbacAuthorizationV1NamespacedRoleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchRbacAuthorizationV1NamespacedRoleError.Create(response, ct);
}
