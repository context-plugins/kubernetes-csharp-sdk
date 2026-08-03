using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse : IErrorResponse<ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerError>
{
    public static ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse Instance { get; } = new();

    private ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse()
    {
    }

    public Task<ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceAutoscalingV2NamespacedHorizontalPodAutoscalerError.Create(response, ct);
}
