using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAutoscalingV2HorizontalPodAutoscalerListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAutoscalingV2HorizontalPodAutoscalerListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAutoscalingV2HorizontalPodAutoscalerListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAutoscalingV2HorizontalPodAutoscalerListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAutoscalingV2HorizontalPodAutoscalerListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAutoscalingV2HorizontalPodAutoscalerListForAllNamespacesErrorResponse : IErrorResponse<WatchAutoscalingV2HorizontalPodAutoscalerListForAllNamespacesError>
{
    public static WatchAutoscalingV2HorizontalPodAutoscalerListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchAutoscalingV2HorizontalPodAutoscalerListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchAutoscalingV2HorizontalPodAutoscalerListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchAutoscalingV2HorizontalPodAutoscalerListForAllNamespacesError.Create(response, ct);
}
