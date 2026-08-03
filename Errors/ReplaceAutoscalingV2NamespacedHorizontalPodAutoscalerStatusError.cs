using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerStatusErrorResponse : IErrorResponse<ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError>
{
    public static ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerStatusErrorResponse Instance { get; } = new();

    private ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerStatusErrorResponse()
    {
    }

    public Task<ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError.Create(response, ct);
}
