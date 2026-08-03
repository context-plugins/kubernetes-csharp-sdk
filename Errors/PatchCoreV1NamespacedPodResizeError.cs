using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NamespacedPodResizeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NamespacedPodResizeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NamespacedPodResizeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NamespacedPodResizeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NamespacedPodResizeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NamespacedPodResizeErrorResponse : IErrorResponse<PatchCoreV1NamespacedPodResizeError>
{
    public static PatchCoreV1NamespacedPodResizeErrorResponse Instance { get; } = new();

    private PatchCoreV1NamespacedPodResizeErrorResponse()
    {
    }

    public Task<PatchCoreV1NamespacedPodResizeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchCoreV1NamespacedPodResizeError.Create(response, ct);
}
