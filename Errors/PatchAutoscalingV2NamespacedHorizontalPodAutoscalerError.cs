using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAutoscalingV2NamespacedHorizontalPodAutoscalerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAutoscalingV2NamespacedHorizontalPodAutoscalerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAutoscalingV2NamespacedHorizontalPodAutoscalerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAutoscalingV2NamespacedHorizontalPodAutoscalerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAutoscalingV2NamespacedHorizontalPodAutoscalerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse : IErrorResponse<PatchAutoscalingV2NamespacedHorizontalPodAutoscalerError>
{
    public static PatchAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse Instance { get; } = new();

    private PatchAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse()
    {
    }

    public Task<PatchAutoscalingV2NamespacedHorizontalPodAutoscalerError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchAutoscalingV2NamespacedHorizontalPodAutoscalerError.Create(response, ct);
}
