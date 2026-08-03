using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1NamespacedServiceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1NamespacedServiceError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1NamespacedServiceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1NamespacedServiceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1NamespacedServiceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1NamespacedServiceErrorResponse : IErrorResponse<ListCoreV1NamespacedServiceError>
{
    public static ListCoreV1NamespacedServiceErrorResponse Instance { get; } = new();

    private ListCoreV1NamespacedServiceErrorResponse()
    {
    }

    public Task<ListCoreV1NamespacedServiceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListCoreV1NamespacedServiceError.Create(response, ct);
}
