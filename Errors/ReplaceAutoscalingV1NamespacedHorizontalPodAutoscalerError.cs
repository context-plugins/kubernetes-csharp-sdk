using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse : IErrorResponse<ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerError>
{
    public static ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse Instance { get; } = new();

    private ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse()
    {
    }

    public Task<ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceAutoscalingV1NamespacedHorizontalPodAutoscalerError.Create(response, ct);
}
