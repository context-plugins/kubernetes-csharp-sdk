using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NamespacedServiceStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NamespacedServiceStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NamespacedServiceStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NamespacedServiceStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NamespacedServiceStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NamespacedServiceStatusErrorResponse : IErrorResponse<PatchCoreV1NamespacedServiceStatusError>
{
    public static PatchCoreV1NamespacedServiceStatusErrorResponse Instance { get; } = new();

    private PatchCoreV1NamespacedServiceStatusErrorResponse()
    {
    }

    public Task<PatchCoreV1NamespacedServiceStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchCoreV1NamespacedServiceStatusError.Create(response, ct);
}
