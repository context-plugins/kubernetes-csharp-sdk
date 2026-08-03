using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NamespacedResourceQuotaError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NamespacedResourceQuotaError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NamespacedResourceQuotaError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NamespacedResourceQuotaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NamespacedResourceQuotaError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NamespacedResourceQuotaErrorResponse : IErrorResponse<PatchCoreV1NamespacedResourceQuotaError>
{
    public static PatchCoreV1NamespacedResourceQuotaErrorResponse Instance { get; } = new();

    private PatchCoreV1NamespacedResourceQuotaErrorResponse()
    {
    }

    public Task<PatchCoreV1NamespacedResourceQuotaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchCoreV1NamespacedResourceQuotaError.Create(response, ct);
}
