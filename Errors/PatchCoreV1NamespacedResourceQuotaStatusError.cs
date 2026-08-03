using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NamespacedResourceQuotaStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NamespacedResourceQuotaStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NamespacedResourceQuotaStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NamespacedResourceQuotaStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NamespacedResourceQuotaStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NamespacedResourceQuotaStatusErrorResponse : IErrorResponse<PatchCoreV1NamespacedResourceQuotaStatusError>
{
    public static PatchCoreV1NamespacedResourceQuotaStatusErrorResponse Instance { get; } = new();

    private PatchCoreV1NamespacedResourceQuotaStatusErrorResponse()
    {
    }

    public Task<PatchCoreV1NamespacedResourceQuotaStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchCoreV1NamespacedResourceQuotaStatusError.Create(response, ct);
}
