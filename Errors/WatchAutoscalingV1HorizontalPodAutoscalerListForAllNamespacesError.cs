using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAutoscalingV1HorizontalPodAutoscalerListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAutoscalingV1HorizontalPodAutoscalerListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAutoscalingV1HorizontalPodAutoscalerListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAutoscalingV1HorizontalPodAutoscalerListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAutoscalingV1HorizontalPodAutoscalerListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAutoscalingV1HorizontalPodAutoscalerListForAllNamespacesErrorResponse : IErrorResponse<WatchAutoscalingV1HorizontalPodAutoscalerListForAllNamespacesError>
{
    public static WatchAutoscalingV1HorizontalPodAutoscalerListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchAutoscalingV1HorizontalPodAutoscalerListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchAutoscalingV1HorizontalPodAutoscalerListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchAutoscalingV1HorizontalPodAutoscalerListForAllNamespacesError.Create(response, ct);
}
