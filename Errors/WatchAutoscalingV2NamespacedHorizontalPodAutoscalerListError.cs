using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAutoscalingV2NamespacedHorizontalPodAutoscalerListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAutoscalingV2NamespacedHorizontalPodAutoscalerListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAutoscalingV2NamespacedHorizontalPodAutoscalerListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAutoscalingV2NamespacedHorizontalPodAutoscalerListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAutoscalingV2NamespacedHorizontalPodAutoscalerListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAutoscalingV2NamespacedHorizontalPodAutoscalerListErrorResponse : IErrorResponse<WatchAutoscalingV2NamespacedHorizontalPodAutoscalerListError>
{
    public static WatchAutoscalingV2NamespacedHorizontalPodAutoscalerListErrorResponse Instance { get; } = new();

    private WatchAutoscalingV2NamespacedHorizontalPodAutoscalerListErrorResponse()
    {
    }

    public Task<WatchAutoscalingV2NamespacedHorizontalPodAutoscalerListError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchAutoscalingV2NamespacedHorizontalPodAutoscalerListError.Create(response, ct);
}
