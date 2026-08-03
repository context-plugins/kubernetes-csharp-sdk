using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1NamespacedResourceQuotaError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1NamespacedResourceQuotaError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1NamespacedResourceQuotaError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1NamespacedResourceQuotaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1NamespacedResourceQuotaError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1NamespacedResourceQuotaErrorResponse : IErrorResponse<ReadCoreV1NamespacedResourceQuotaError>
{
    public static ReadCoreV1NamespacedResourceQuotaErrorResponse Instance { get; } = new();

    private ReadCoreV1NamespacedResourceQuotaErrorResponse()
    {
    }

    public Task<ReadCoreV1NamespacedResourceQuotaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadCoreV1NamespacedResourceQuotaError.Create(response, ct);
}
