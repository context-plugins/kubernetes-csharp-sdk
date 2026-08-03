using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchRbacAuthorizationV1NamespacedRoleListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchRbacAuthorizationV1NamespacedRoleListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchRbacAuthorizationV1NamespacedRoleListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchRbacAuthorizationV1NamespacedRoleListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchRbacAuthorizationV1NamespacedRoleListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchRbacAuthorizationV1NamespacedRoleListErrorResponse : IErrorResponse<WatchRbacAuthorizationV1NamespacedRoleListError>
{
    public static WatchRbacAuthorizationV1NamespacedRoleListErrorResponse Instance { get; } = new();

    private WatchRbacAuthorizationV1NamespacedRoleListErrorResponse()
    {
    }

    public Task<WatchRbacAuthorizationV1NamespacedRoleListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchRbacAuthorizationV1NamespacedRoleListError.Create(response, ct);
}
