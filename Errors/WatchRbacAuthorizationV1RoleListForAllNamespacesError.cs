using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchRbacAuthorizationV1RoleListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchRbacAuthorizationV1RoleListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchRbacAuthorizationV1RoleListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchRbacAuthorizationV1RoleListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchRbacAuthorizationV1RoleListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchRbacAuthorizationV1RoleListForAllNamespacesErrorResponse : IErrorResponse<WatchRbacAuthorizationV1RoleListForAllNamespacesError>
{
    public static WatchRbacAuthorizationV1RoleListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchRbacAuthorizationV1RoleListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchRbacAuthorizationV1RoleListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchRbacAuthorizationV1RoleListForAllNamespacesError.Create(response, ct);
}
