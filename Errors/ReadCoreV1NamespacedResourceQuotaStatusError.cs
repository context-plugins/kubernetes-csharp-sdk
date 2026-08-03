using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1NamespacedResourceQuotaStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1NamespacedResourceQuotaStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1NamespacedResourceQuotaStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1NamespacedResourceQuotaStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1NamespacedResourceQuotaStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1NamespacedResourceQuotaStatusErrorResponse : IErrorResponse<ReadCoreV1NamespacedResourceQuotaStatusError>
{
    public static ReadCoreV1NamespacedResourceQuotaStatusErrorResponse Instance { get; } = new();

    private ReadCoreV1NamespacedResourceQuotaStatusErrorResponse()
    {
    }

    public Task<ReadCoreV1NamespacedResourceQuotaStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadCoreV1NamespacedResourceQuotaStatusError.Create(response, ct);
}
