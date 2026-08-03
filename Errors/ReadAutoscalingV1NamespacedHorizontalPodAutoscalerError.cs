using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAutoscalingV1NamespacedHorizontalPodAutoscalerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAutoscalingV1NamespacedHorizontalPodAutoscalerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAutoscalingV1NamespacedHorizontalPodAutoscalerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAutoscalingV1NamespacedHorizontalPodAutoscalerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAutoscalingV1NamespacedHorizontalPodAutoscalerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse : IErrorResponse<ReadAutoscalingV1NamespacedHorizontalPodAutoscalerError>
{
    public static ReadAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse Instance { get; } = new();

    private ReadAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse()
    {
    }

    public Task<ReadAutoscalingV1NamespacedHorizontalPodAutoscalerError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadAutoscalingV1NamespacedHorizontalPodAutoscalerError.Create(response, ct);
}
