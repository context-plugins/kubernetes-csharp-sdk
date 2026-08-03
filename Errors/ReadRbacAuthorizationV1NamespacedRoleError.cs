using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadRbacAuthorizationV1NamespacedRoleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadRbacAuthorizationV1NamespacedRoleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadRbacAuthorizationV1NamespacedRoleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadRbacAuthorizationV1NamespacedRoleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadRbacAuthorizationV1NamespacedRoleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadRbacAuthorizationV1NamespacedRoleErrorResponse : IErrorResponse<ReadRbacAuthorizationV1NamespacedRoleError>
{
    public static ReadRbacAuthorizationV1NamespacedRoleErrorResponse Instance { get; } = new();

    private ReadRbacAuthorizationV1NamespacedRoleErrorResponse()
    {
    }

    public Task<ReadRbacAuthorizationV1NamespacedRoleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadRbacAuthorizationV1NamespacedRoleError.Create(response, ct);
}
