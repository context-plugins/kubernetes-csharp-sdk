using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NamespacedServiceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NamespacedServiceError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NamespacedServiceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NamespacedServiceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NamespacedServiceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NamespacedServiceErrorResponse : IErrorResponse<PatchCoreV1NamespacedServiceError>
{
    public static PatchCoreV1NamespacedServiceErrorResponse Instance { get; } = new();

    private PatchCoreV1NamespacedServiceErrorResponse()
    {
    }

    public Task<PatchCoreV1NamespacedServiceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchCoreV1NamespacedServiceError.Create(response, ct);
}
