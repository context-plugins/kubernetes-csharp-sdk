using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1NamespacedResourceQuotaError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1NamespacedResourceQuotaError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1NamespacedResourceQuotaError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1NamespacedResourceQuotaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1NamespacedResourceQuotaError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1NamespacedResourceQuotaErrorResponse : IErrorResponse<ListCoreV1NamespacedResourceQuotaError>
{
    public static ListCoreV1NamespacedResourceQuotaErrorResponse Instance { get; } = new();

    private ListCoreV1NamespacedResourceQuotaErrorResponse()
    {
    }

    public Task<ListCoreV1NamespacedResourceQuotaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListCoreV1NamespacedResourceQuotaError.Create(response, ct);
}
