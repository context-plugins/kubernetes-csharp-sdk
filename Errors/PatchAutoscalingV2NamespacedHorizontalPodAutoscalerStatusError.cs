using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAutoscalingV2NamespacedHorizontalPodAutoscalerStatusErrorResponse : IErrorResponse<PatchAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError>
{
    public static PatchAutoscalingV2NamespacedHorizontalPodAutoscalerStatusErrorResponse Instance { get; } = new();

    private PatchAutoscalingV2NamespacedHorizontalPodAutoscalerStatusErrorResponse()
    {
    }

    public Task<PatchAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        PatchAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError.Create(response, ct);
}
