using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAutoscalingV2NamespacedHorizontalPodAutoscalerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAutoscalingV2NamespacedHorizontalPodAutoscalerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAutoscalingV2NamespacedHorizontalPodAutoscalerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAutoscalingV2NamespacedHorizontalPodAutoscalerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAutoscalingV2NamespacedHorizontalPodAutoscalerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse : IErrorResponse<WatchAutoscalingV2NamespacedHorizontalPodAutoscalerError>
{
    public static WatchAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse Instance { get; } = new();

    private WatchAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse()
    {
    }

    public Task<WatchAutoscalingV2NamespacedHorizontalPodAutoscalerError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchAutoscalingV2NamespacedHorizontalPodAutoscalerError.Create(response, ct);
}
