using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchRbacAuthorizationV1NamespacedRoleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchRbacAuthorizationV1NamespacedRoleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchRbacAuthorizationV1NamespacedRoleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchRbacAuthorizationV1NamespacedRoleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchRbacAuthorizationV1NamespacedRoleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchRbacAuthorizationV1NamespacedRoleErrorResponse : IErrorResponse<WatchRbacAuthorizationV1NamespacedRoleError>
{
    public static WatchRbacAuthorizationV1NamespacedRoleErrorResponse Instance { get; } = new();

    private WatchRbacAuthorizationV1NamespacedRoleErrorResponse()
    {
    }

    public Task<WatchRbacAuthorizationV1NamespacedRoleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchRbacAuthorizationV1NamespacedRoleError.Create(response, ct);
}
