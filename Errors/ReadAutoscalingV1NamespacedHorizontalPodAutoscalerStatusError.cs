using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAutoscalingV1NamespacedHorizontalPodAutoscalerStatusErrorResponse : IErrorResponse<ReadAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError>
{
    public static ReadAutoscalingV1NamespacedHorizontalPodAutoscalerStatusErrorResponse Instance { get; } = new();

    private ReadAutoscalingV1NamespacedHorizontalPodAutoscalerStatusErrorResponse()
    {
    }

    public Task<ReadAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReadAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError.Create(response, ct);
}
