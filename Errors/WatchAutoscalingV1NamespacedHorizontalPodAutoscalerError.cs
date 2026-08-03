using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAutoscalingV1NamespacedHorizontalPodAutoscalerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAutoscalingV1NamespacedHorizontalPodAutoscalerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAutoscalingV1NamespacedHorizontalPodAutoscalerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAutoscalingV1NamespacedHorizontalPodAutoscalerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAutoscalingV1NamespacedHorizontalPodAutoscalerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse : IErrorResponse<WatchAutoscalingV1NamespacedHorizontalPodAutoscalerError>
{
    public static WatchAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse Instance { get; } = new();

    private WatchAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse()
    {
    }

    public Task<WatchAutoscalingV1NamespacedHorizontalPodAutoscalerError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchAutoscalingV1NamespacedHorizontalPodAutoscalerError.Create(response, ct);
}
