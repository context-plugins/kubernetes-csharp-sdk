using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1NamespacedServiceAccountError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1NamespacedServiceAccountError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1NamespacedServiceAccountError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1NamespacedServiceAccountError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1NamespacedServiceAccountError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1NamespacedServiceAccountErrorResponse : IErrorResponse<ListCoreV1NamespacedServiceAccountError>
{
    public static ListCoreV1NamespacedServiceAccountErrorResponse Instance { get; } = new();

    private ListCoreV1NamespacedServiceAccountErrorResponse()
    {
    }

    public Task<ListCoreV1NamespacedServiceAccountError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListCoreV1NamespacedServiceAccountError.Create(response, ct);
}
