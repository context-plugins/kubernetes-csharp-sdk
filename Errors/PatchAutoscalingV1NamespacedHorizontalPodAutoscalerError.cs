using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAutoscalingV1NamespacedHorizontalPodAutoscalerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAutoscalingV1NamespacedHorizontalPodAutoscalerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAutoscalingV1NamespacedHorizontalPodAutoscalerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAutoscalingV1NamespacedHorizontalPodAutoscalerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAutoscalingV1NamespacedHorizontalPodAutoscalerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse : IErrorResponse<PatchAutoscalingV1NamespacedHorizontalPodAutoscalerError>
{
    public static PatchAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse Instance { get; } = new();

    private PatchAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse()
    {
    }

    public Task<PatchAutoscalingV1NamespacedHorizontalPodAutoscalerError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchAutoscalingV1NamespacedHorizontalPodAutoscalerError.Create(response, ct);
}
