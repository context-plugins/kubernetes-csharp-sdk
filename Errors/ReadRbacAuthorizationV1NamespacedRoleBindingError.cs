using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadRbacAuthorizationV1NamespacedRoleBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadRbacAuthorizationV1NamespacedRoleBindingError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadRbacAuthorizationV1NamespacedRoleBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadRbacAuthorizationV1NamespacedRoleBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadRbacAuthorizationV1NamespacedRoleBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadRbacAuthorizationV1NamespacedRoleBindingErrorResponse : IErrorResponse<ReadRbacAuthorizationV1NamespacedRoleBindingError>
{
    public static ReadRbacAuthorizationV1NamespacedRoleBindingErrorResponse Instance { get; } = new();

    private ReadRbacAuthorizationV1NamespacedRoleBindingErrorResponse()
    {
    }

    public Task<ReadRbacAuthorizationV1NamespacedRoleBindingError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadRbacAuthorizationV1NamespacedRoleBindingError.Create(response, ct);
}
