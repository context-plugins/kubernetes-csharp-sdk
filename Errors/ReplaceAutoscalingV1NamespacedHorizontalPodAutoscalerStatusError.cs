using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerStatusErrorResponse : IErrorResponse<ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError>
{
    public static ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerStatusErrorResponse Instance { get; } = new();

    private ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerStatusErrorResponse()
    {
    }

    public Task<ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerStatusError.Create(response, ct);
}
