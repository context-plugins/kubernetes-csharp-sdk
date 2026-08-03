using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAutoscalingV1NamespacedHorizontalPodAutoscalerStatusErrorResponse : IErrorResponse<PatchAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError>
{
    public static PatchAutoscalingV1NamespacedHorizontalPodAutoscalerStatusErrorResponse Instance { get; } = new();

    private PatchAutoscalingV1NamespacedHorizontalPodAutoscalerStatusErrorResponse()
    {
    }

    public Task<PatchAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        PatchAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError.Create(response, ct);
}
