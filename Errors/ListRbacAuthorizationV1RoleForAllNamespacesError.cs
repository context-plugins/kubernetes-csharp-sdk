using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListRbacAuthorizationV1RoleForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListRbacAuthorizationV1RoleForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListRbacAuthorizationV1RoleForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListRbacAuthorizationV1RoleForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListRbacAuthorizationV1RoleForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListRbacAuthorizationV1RoleForAllNamespacesErrorResponse : IErrorResponse<ListRbacAuthorizationV1RoleForAllNamespacesError>
{
    public static ListRbacAuthorizationV1RoleForAllNamespacesErrorResponse Instance { get; } = new();

    private ListRbacAuthorizationV1RoleForAllNamespacesErrorResponse()
    {
    }

    public Task<ListRbacAuthorizationV1RoleForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListRbacAuthorizationV1RoleForAllNamespacesError.Create(response, ct);
}
