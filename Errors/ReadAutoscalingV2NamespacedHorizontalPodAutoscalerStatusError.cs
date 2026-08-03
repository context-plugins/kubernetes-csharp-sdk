using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAutoscalingV2NamespacedHorizontalPodAutoscalerStatusErrorResponse : IErrorResponse<ReadAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError>
{
    public static ReadAutoscalingV2NamespacedHorizontalPodAutoscalerStatusErrorResponse Instance { get; } = new();

    private ReadAutoscalingV2NamespacedHorizontalPodAutoscalerStatusErrorResponse()
    {
    }

    public Task<ReadAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReadAutoscalingV2NamespacedHorizontalPodAutoscalerStatusError.Create(response, ct);
}
