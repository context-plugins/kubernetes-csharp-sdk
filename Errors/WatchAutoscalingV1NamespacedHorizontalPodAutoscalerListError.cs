using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAutoscalingV1NamespacedHorizontalPodAutoscalerListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAutoscalingV1NamespacedHorizontalPodAutoscalerListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAutoscalingV1NamespacedHorizontalPodAutoscalerListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAutoscalingV1NamespacedHorizontalPodAutoscalerListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAutoscalingV1NamespacedHorizontalPodAutoscalerListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAutoscalingV1NamespacedHorizontalPodAutoscalerListErrorResponse : IErrorResponse<WatchAutoscalingV1NamespacedHorizontalPodAutoscalerListError>
{
    public static WatchAutoscalingV1NamespacedHorizontalPodAutoscalerListErrorResponse Instance { get; } = new();

    private WatchAutoscalingV1NamespacedHorizontalPodAutoscalerListErrorResponse()
    {
    }

    public Task<WatchAutoscalingV1NamespacedHorizontalPodAutoscalerListError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchAutoscalingV1NamespacedHorizontalPodAutoscalerListError.Create(response, ct);
}
